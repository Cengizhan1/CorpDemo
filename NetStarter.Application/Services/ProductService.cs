using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.File;
using NetStarter.Application.DTOs.Product;
using NetStarter.Application.DTOs.ProductCategory;
using NetStarter.Application.DTOs.Tag;
using NetStarter.Application.Helpers;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;
using NetStarter.Domain.Exceptions;
using NetStarter.Domain.Interfaces;

namespace NetStarter.Application.Services;

public class ProductService
    : CrudService<Product, ProductDto, CreateProductRequest, UpdateProductRequest>,
      IProductService
{
    public ProductService(
        IRepository<Product> repository,
        IMapper mapper,
        IServiceProvider serviceProvider,
        ILanguageContext languageContext)
        : base(repository, mapper, serviceProvider, languageContext) { }

    protected override string GetCacheKeyForEntity(Guid id)
    {
        if (_languageContext.IsAdminRequest)
            return $"{nameof(Product)}:admin:{id}";

        var lang = _languageContext.CurrentLanguage ?? "default";
        return $"{nameof(Product)}:restapi:{lang}:{id}";
    }

    protected override string GetCacheKeyForList(PaginationRequest request)
    {
        if (_languageContext.IsAdminRequest)
            return $"{nameof(Product)}:admin:list:{request.Page}:{request.PageSize}";

        var lang = _languageContext.CurrentLanguage ?? "default";
        return $"{nameof(Product)}:restapi:{lang}:list:{request.Page}:{request.PageSize}";
    }

    protected override IQueryable<Product> BuildQuery()
    {
        return base.BuildQuery()
            .Include(x => x.Translations)
            .Include(x => x.Category)
            .Include(x => x.Image)
            .Include(x => x.Pdf)
            .Include(x => x.Images).ThenInclude(i => i.FileEntity)
            .Include(x => x.Tags).ThenInclude(t => t.Tag);
    }

    protected override ProductDto MapToDto(Product entity)
    {
        var dto = _mapper.Map<ProductDto>(entity);

        dto.Category = _mapper.Map<ProductCategoryDto>(entity.Category);
        dto.Image = entity.Image is not null ? _mapper.Map<FileEntityDto>(entity.Image) : null;
        dto.Pdf = entity.Pdf is not null ? _mapper.Map<FileEntityDto>(entity.Pdf) : null;

        dto.Images = entity.Images?
            .OrderBy(x => x.DisplayOrder)
            .Select(x => new ProductImageDto
            {
                Id = x.Id,
                FileEntityId = x.FileEntityId,
                DisplayOrder = x.DisplayOrder,
                FileEntity = _mapper.Map<FileEntityDto>(x.FileEntity)
            }).ToList();

        dto.Tags = entity.Tags?
            .Select(x => _mapper.Map<TagDto>(x.Tag))
            .ToList();

        if (_languageContext.IsAdminRequest)
        {
            dto.Translations = _mapper.Map<List<ProductTranslationDto>>(entity.Translations);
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
                    dto.Name = translation.Name;
                    dto.Description = translation.Description;
                    dto.DescriptionShort = translation.DescriptionShort;
                    dto.Specifications = translation.Specifications;
                    dto.Documentation = translation.Documentation;
                    dto.Slug = translation.Slug;
                    dto.MetaTitle = translation.MetaTitle;
                    dto.MetaDescription = translation.MetaDescription;
                }
            }
            dto.Translations = null;
        }

        return dto;
    }

    public async Task<ApiResponse<PaginatedResult<ProductDto>>> GetAllAsync(
        PaginationRequest request, Guid? categoryId)
    {
        var query = BuildQuery().AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId.Value);

        var orderedQuery = query
            .OrderByDescending(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedDate);

        var totalCount = await orderedQuery.CountAsync();

        var items = await orderedQuery
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var result = new PaginatedResult<ProductDto>
        {
            Items = items.Select(MapToDto).ToList(),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };

        return ApiResponse<PaginatedResult<ProductDto>>.Succeed(result);
    }

    public override Task<ApiResponse<PaginatedResult<ProductDto>>> GetAllAsync(PaginationRequest request)
        => GetAllAsync(request, null);

    public async Task<ApiResponse<ProductDto>> GetBySlugAsync(string slug)
    {
        var entity = await BuildQuery().FirstOrDefaultAsync(x => x.Slug == slug)
            ?? throw new NotFoundException(nameof(Product), slug);

        return ApiResponse<ProductDto>.Succeed(MapToDto(entity));
    }

    public override async Task<ApiResponse<ProductDto>> CreateAsync(CreateProductRequest request)
    {
        var result = await base.CreateAsync(request);

        if (result.Data is null) return result;

        var entity = await _repository.Query()
            .Include(x => x.Translations)
            .Include(x => x.Images)
            .Include(x => x.Tags)
            .FirstAsync(x => x.Id == result.Data.Id);

        if (request.Translations?.Count > 0)
        {
            foreach (var t in request.Translations)
            {
                var slug = string.IsNullOrWhiteSpace(t.Slug)
                    ? SlugHelper.GenerateSlug(t.Name)
                    : SlugHelper.GenerateSlug(t.Slug);

                entity.Translations.Add(new ProductTranslation
                {
                    EntityId = entity.Id,
                    LanguageCode = t.LanguageCode,
                    Name = t.Name,
                    Description = t.Description,
                    DescriptionShort = t.DescriptionShort,
                    Specifications = t.Specifications,
                    Documentation = t.Documentation,
                    Slug = slug,
                    MetaTitle = t.MetaTitle,
                    MetaDescription = t.MetaDescription
                });
            }
        }

        if (request.ImageIds?.Count > 0)
        {
            var order = 0;
            foreach (var imageId in request.ImageIds)
            {
                entity.Images.Add(new ProductImage
                {
                    ProductId = entity.Id,
                    FileEntityId = imageId,
                    DisplayOrder = order++
                });
            }
        }

        if (request.TagIds?.Count > 0)
        {
            foreach (var tagId in request.TagIds)
            {
                entity.Tags.Add(new ProductTag
                {
                    ProductId = entity.Id,
                    TagId = tagId
                });
            }
        }

        await _repository.SaveChangesAsync();

        var updatedEntity = await BuildQuery().FirstAsync(x => x.Id == entity.Id);
        return ApiResponse<ProductDto>.Succeed(MapToDto(updatedEntity), 201, "Ürün oluşturuldu.");
    }

    public override async Task<ApiResponse<ProductDto>> UpdateAsync(Guid id, UpdateProductRequest request)
    {
        var result = await base.UpdateAsync(id, request);

        if (result.Data is null) return result;

        var entity = await _repository.Query()
            .Include(x => x.Translations)
            .Include(x => x.Images)
            .Include(x => x.Tags)
            .FirstAsync(x => x.Id == id);

        if (request.Translations is not null)
        {
            foreach (var t in request.Translations)
            {
                var existing = entity.Translations
                    .FirstOrDefault(x => x.LanguageCode == t.LanguageCode);

                if (existing is not null)
                {
                    existing.Name = t.Name;
                    existing.Description = t.Description;
                    existing.DescriptionShort = t.DescriptionShort;
                    existing.Specifications = t.Specifications;
                    existing.Documentation = t.Documentation;
                    if (!string.IsNullOrWhiteSpace(t.Slug))
                        existing.Slug = SlugHelper.GenerateSlug(t.Slug);
                    existing.MetaTitle = t.MetaTitle;
                    existing.MetaDescription = t.MetaDescription;
                }
                else
                {
                    var slug = string.IsNullOrWhiteSpace(t.Slug)
                        ? SlugHelper.GenerateSlug(t.Name)
                        : SlugHelper.GenerateSlug(t.Slug);

                    entity.Translations.Add(new ProductTranslation
                    {
                        EntityId = entity.Id,
                        LanguageCode = t.LanguageCode,
                        Name = t.Name,
                        Description = t.Description,
                        DescriptionShort = t.DescriptionShort,
                        Specifications = t.Specifications,
                        Documentation = t.Documentation,
                        Slug = slug,
                        MetaTitle = t.MetaTitle,
                        MetaDescription = t.MetaDescription
                    });
                }
            }
        }

        if (request.ImageIds is not null)
        {
            entity.Images.Clear();
            var order = 0;
            foreach (var imageId in request.ImageIds)
            {
                entity.Images.Add(new ProductImage
                {
                    ProductId = entity.Id,
                    FileEntityId = imageId,
                    DisplayOrder = order++
                });
            }
        }

        if (request.TagIds is not null)
        {
            entity.Tags.Clear();
            foreach (var tagId in request.TagIds)
            {
                entity.Tags.Add(new ProductTag
                {
                    ProductId = entity.Id,
                    TagId = tagId
                });
            }
        }

        await _repository.SaveChangesAsync();

        var updatedEntity = await BuildQuery().FirstAsync(x => x.Id == entity.Id);
        return ApiResponse<ProductDto>.Succeed(MapToDto(updatedEntity), message: "Ürün güncellendi.");
    }
}
