using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Setting;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;
using NetStarter.Domain.Exceptions;
using NetStarter.Domain.Interfaces;

namespace NetStarter.Application.Services;

public class SettingService
    : CrudService<Setting, SettingDto, CreateSettingRequest, UpdateSettingRequest>,
      ISettingService
{
    public SettingService(
        IRepository<Setting> repository,
        IMapper mapper,
        IServiceProvider serviceProvider,
        ILanguageContext languageContext)
        : base(repository, mapper, serviceProvider, languageContext) { }

    protected override string GetCacheKeyForEntity(Guid id)
    {
        if (_languageContext.IsAdminRequest)
            return $"{nameof(Setting)}:admin:{id}";

        var lang = _languageContext.CurrentLanguage ?? "default";
        return $"{nameof(Setting)}:restapi:{lang}:{id}";
    }

    protected override string GetCacheKeyForList(PaginationRequest request)
        => GetCacheKeyForAll();

    private string GetCacheKeyForAll()
    {
        if (_languageContext.IsAdminRequest)
            return $"{nameof(Setting)}:admin:list:all";

        var lang = _languageContext.CurrentLanguage ?? "default";
        return $"{nameof(Setting)}:restapi:{lang}:list:all";
    }

    private string GetCacheKeyForKey(string key)
    {
        if (_languageContext.IsAdminRequest)
            return $"{nameof(Setting)}:admin:key:{key}";

        var lang = _languageContext.CurrentLanguage ?? "default";
        return $"{nameof(Setting)}:restapi:{lang}:key:{key}";
    }

    private string GetCacheKeyForGroup(string group)
    {
        if (_languageContext.IsAdminRequest)
            return $"{nameof(Setting)}:admin:group:{group}";

        var lang = _languageContext.CurrentLanguage ?? "default";
        return $"{nameof(Setting)}:restapi:{lang}:group:{group}";
    }

    protected override IQueryable<Setting> BuildQuery()
    {
        return base.BuildQuery().Include(x => x.Translations);
    }

    protected override SettingDto MapToDto(Setting entity)
    {
        var dto = _mapper.Map<SettingDto>(entity);

        if (_languageContext.IsAdminRequest)
        {
            dto.Translations = _mapper.Map<List<SettingTranslationDto>>(entity.Translations);
        }
        else
        {
            var lang = _languageContext.CurrentLanguage;
            if (lang is not null)
            {
                var translation = entity.Translations?
                    .FirstOrDefault(t => t.LanguageCode == lang);
                if (translation is not null)
                {
                    dto.Value = translation.Value;
                }
            }
            dto.Translations = null;
        }

        return dto;
    }

    public async Task<ApiResponse<List<SettingDto>>> GetAllAsync()
    {
        if (_cacheService is not null)
        {
            var cacheKey = GetCacheKeyForAll();
            var cached = await _cacheService.GetAsync<List<SettingDto>>(cacheKey);
            if (cached is not null)
                return ApiResponse<List<SettingDto>>.Succeed(cached);
        }

        var entities = await BuildQuery()
            .OrderBy(x => x.Group)
            .ThenBy(x => x.Key)
            .ToListAsync();

        var dtos = entities.Select(MapToDto).ToList();

        if (_cacheService is not null)
            await _cacheService.SetAsync(GetCacheKeyForAll(), dtos, GetCacheExpiration());

        return ApiResponse<List<SettingDto>>.Succeed(dtos);
    }

    public async Task<ApiResponse<SettingDto>> GetByKeyAsync(string key)
    {
        if (_cacheService is not null)
        {
            var cacheKey = GetCacheKeyForKey(key);
            var cached = await _cacheService.GetAsync<SettingDto>(cacheKey);
            if (cached is not null)
                return ApiResponse<SettingDto>.Succeed(cached);
        }

        var entity = await BuildQuery().FirstOrDefaultAsync(x => x.Key == key)
            ?? throw new NotFoundException(nameof(Setting), key);

        var dto = MapToDto(entity);

        if (_cacheService is not null)
            await _cacheService.SetAsync(GetCacheKeyForKey(key), dto, TimeSpan.FromMinutes(120));

        return ApiResponse<SettingDto>.Succeed(dto);
    }

    public async Task<ApiResponse<List<SettingDto>>> GetByGroupAsync(string group)
    {
        if (_cacheService is not null)
        {
            var cacheKey = GetCacheKeyForGroup(group);
            var cached = await _cacheService.GetAsync<List<SettingDto>>(cacheKey);
            if (cached is not null)
                return ApiResponse<List<SettingDto>>.Succeed(cached);
        }

        var entities = await BuildQuery()
            .Where(x => x.Group == group)
            .OrderBy(x => x.Key)
            .ToListAsync();

        var dtos = entities.Select(MapToDto).ToList();

        if (_cacheService is not null)
            await _cacheService.SetAsync(GetCacheKeyForGroup(group), dtos, TimeSpan.FromMinutes(120));

        return ApiResponse<List<SettingDto>>.Succeed(dtos);
    }

    public override async Task<ApiResponse<SettingDto>> CreateAsync(CreateSettingRequest request)
    {
        var result = await base.CreateAsync(request);

        if (request.Translations?.Count > 0 && result.Data is not null)
        {
            var entity = await _repository.Query()
                .Include(x => x.Translations)
                .FirstAsync(x => x.Id == result.Data.Id);

            foreach (var t in request.Translations)
            {
                entity.Translations.Add(new SettingTranslation
                {
                    EntityId = entity.Id,
                    LanguageCode = t.LanguageCode,
                    Value = t.Value
                });
            }

            await _repository.SaveChangesAsync();
            result.Data.Translations = _mapper.Map<List<SettingTranslationDto>>(entity.Translations);
        }

        return result;
    }

    public override async Task<ApiResponse<SettingDto>> UpdateAsync(Guid id, UpdateSettingRequest request)
    {
        var result = await base.UpdateAsync(id, request);

        if (request.Translations is not null && result.Data is not null)
        {
            var entity = await _repository.Query()
                .Include(x => x.Translations)
                .FirstAsync(x => x.Id == id);

            foreach (var t in request.Translations)
            {
                var existing = entity.Translations
                    .FirstOrDefault(x => x.LanguageCode == t.LanguageCode);

                if (existing is not null)
                {
                    existing.Value = t.Value;
                }
                else
                {
                    entity.Translations.Add(new SettingTranslation
                    {
                        EntityId = entity.Id,
                        LanguageCode = t.LanguageCode,
                        Value = t.Value
                    });
                }
            }

            await _repository.SaveChangesAsync();
            result.Data.Translations = _mapper.Map<List<SettingTranslationDto>>(entity.Translations);
        }

        return result;
    }
}
