using System.Reflection;
using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.Helpers;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Common;
using NetStarter.Domain.Exceptions;
using NetStarter.Domain.Interfaces;
using ValidationException = NetStarter.Domain.Exceptions.ValidationException;

namespace NetStarter.Application.Services;

public class CrudService<TEntity, TDto, TCreateRequest, TUpdateRequest>
    : ICrudService<TEntity, TDto, TCreateRequest, TUpdateRequest>
    where TEntity : BaseEntity
{
    protected readonly IRepository<TEntity> _repository;
    protected readonly IMapper _mapper;
    protected readonly IServiceProvider _serviceProvider;
    protected readonly ILanguageContext _languageContext;
    protected readonly ICacheService? _cacheService;

    public CrudService(
        IRepository<TEntity> repository,
        IMapper mapper,
        IServiceProvider serviceProvider,
        ILanguageContext languageContext)
    {
        _repository = repository;
        _mapper = mapper;
        _serviceProvider = serviceProvider;
        _languageContext = languageContext;
        _cacheService = serviceProvider.GetService<ICacheService>();
    }
    private bool IsCacheable => _cacheService is not null
        && typeof(ICacheable).IsAssignableFrom(typeof(TEntity));

    private static bool IsSortable => typeof(ISortable).IsAssignableFrom(typeof(TEntity));

    private static bool IsSeoable => typeof(ISeoable).IsAssignableFrom(typeof(TEntity));

    public virtual async Task<ApiResponse<TDto>> GetByIdAsync(Guid id)
    {
        if (IsCacheable)
        {
            var cacheKey = GetCacheKeyForEntity(id);
            var cached = await _cacheService!.GetAsync<TDto>(cacheKey);
            if (cached is not null)
                return ApiResponse<TDto>.Succeed(cached);
        }

        var entity = await BuildQuery().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new NotFoundException(typeof(TEntity).Name, id);

        var dto = MapToDto(entity);

        if (IsCacheable)
            await _cacheService!.SetAsync(GetCacheKeyForEntity(id), dto, GetCacheExpiration());

        return ApiResponse<TDto>.Succeed(dto);
    }

    public virtual async Task<ApiResponse<PaginatedResult<TDto>>> GetAllAsync(PaginationRequest request)
    {
        if (IsCacheable)
        {
            var cacheKey = GetCacheKeyForList(request);
            var cached = await _cacheService!.GetAsync<PaginatedResult<TDto>>(cacheKey);
            if (cached is not null)
                return ApiResponse<PaginatedResult<TDto>>.Succeed(cached);
        }

        IOrderedQueryable<TEntity> orderedQuery;
        if (IsSortable)
            orderedQuery = BuildQuery()
                .OrderByDescending(x => ((ISortable)x).DisplayOrder)
                .ThenByDescending(x => x.CreatedDate);
        else
            orderedQuery = BuildQuery().OrderByDescending(x => x.CreatedDate);

        var totalCount = await orderedQuery.CountAsync();

        var items = await orderedQuery
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var result = new PaginatedResult<TDto>
        {
            Items = items.Select(MapToDto).ToList(),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };

        if (IsCacheable)
            await _cacheService!.SetAsync(GetCacheKeyForList(request), result, GetCacheExpiration());

        return ApiResponse<PaginatedResult<TDto>>.Succeed(result);
    }

    public virtual async Task<ApiResponse<TDto>> CreateAsync(TCreateRequest request)
    {
        await ValidateAsync(request);

        var entity = _mapper.Map<TEntity>(request);

        if (IsSeoable && entity is ISeoable seoableEntity)
        {
            if (string.IsNullOrWhiteSpace(seoableEntity.Slug))
            {
                var nameProp = typeof(TEntity).GetProperty("Name");
                var nameValue = nameProp?.GetValue(entity) as string;
                if (!string.IsNullOrWhiteSpace(nameValue))
                    seoableEntity.Slug = SlugHelper.GenerateSlug(nameValue);
            }
            else
            {
                seoableEntity.Slug = SlugHelper.GenerateSlug(seoableEntity.Slug);
            }
        }

        await _repository.AddAsync(entity);
        await _repository.SaveChangesAsync();

        if (IsCacheable)
            await _cacheService!.RemoveByPrefixAsync(GetCachePrefix());

        return ApiResponse<TDto>.Succeed(MapToDto(entity), 201, "Kayıt oluşturuldu.");
    }

    public virtual async Task<ApiResponse<TDto>> UpdateAsync(Guid id, TUpdateRequest request)
    {
        await ValidateAsync(request);

        var entity = await BuildQuery().FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new NotFoundException(typeof(TEntity).Name, id);

        _mapper.Map(request, entity);

        if (IsSeoable && entity is ISeoable seoableEntity)
        {
            if (!string.IsNullOrWhiteSpace(seoableEntity.Slug))
                seoableEntity.Slug = SlugHelper.GenerateSlug(seoableEntity.Slug);
        }

        await _repository.UpdateAsync(entity);
        await _repository.SaveChangesAsync();

        if (IsCacheable)
            await _cacheService!.RemoveByPrefixAsync(GetCachePrefix());

        return ApiResponse<TDto>.Succeed(MapToDto(entity), message: "Kayıt güncellendi.");
    }

    public virtual async Task<ApiResponse<bool>> DeleteAsync(Guid id)
    {
        _ = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(typeof(TEntity).Name, id);

        await _repository.DeleteAsync(id);
        await _repository.SaveChangesAsync();

        if (IsCacheable)
            await _cacheService!.RemoveByPrefixAsync(GetCachePrefix());

        return ApiResponse<bool>.Succeed(true, message: "Kayıt silindi.");
    }

    protected virtual IQueryable<TEntity> BuildQuery()
    {
        return _repository.Query();
    }

    protected virtual TDto MapToDto(TEntity entity)
    {
        return _mapper.Map<TDto>(entity);
    }

    protected virtual string GetCacheKeyForEntity(Guid id)
        => $"{typeof(TEntity).Name}:{id}";

    protected virtual string GetCacheKeyForList(PaginationRequest request)
        => $"{typeof(TEntity).Name}:list:{request.Page}:{request.PageSize}";

    protected virtual string GetCachePrefix()
        => $"{typeof(TEntity).Name}:";

    protected virtual TimeSpan GetCacheExpiration()
    {
        var prop = typeof(TEntity).GetProperty(
            nameof(ICacheable.CacheExpirationMinutes),
            BindingFlags.Public | BindingFlags.Static);
        var minutes = prop?.GetValue(null) as int? ?? 30;
        return TimeSpan.FromMinutes(minutes);
    }

    protected async Task ValidateAsync<T>(T request)
    {
        var validator = _serviceProvider.GetService<IValidator<T>>();
        if (validator is null) return;

        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            var errors = result.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToList());
            throw new ValidationException(errors);
        }
    }
}
