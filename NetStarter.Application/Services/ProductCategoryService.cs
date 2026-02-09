using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.ProductCategory;
using NetStarter.Application.Helpers;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;
using NetStarter.Domain.Interfaces;

namespace NetStarter.Application.Services;

public class ProductCategoryService
    : CrudService<ProductCategory, ProductCategoryDto, CreateProductCategoryRequest, UpdateProductCategoryRequest>,
      IProductCategoryService
{
    public ProductCategoryService(
        IRepository<ProductCategory> repository,
        IMapper mapper,
        IServiceProvider serviceProvider,
        ILanguageContext languageContext)
        : base(repository, mapper, serviceProvider, languageContext) { }

    protected override string GetCacheKeyForEntity(Guid id)
    {
        if (_languageContext.IsAdminRequest)
            return $"{nameof(ProductCategory)}:admin:{id}";

        var lang = _languageContext.CurrentLanguage ?? "default";
        return $"{nameof(ProductCategory)}:restapi:{lang}:{id}";
    }

    protected override string GetCacheKeyForList(PaginationRequest request)
    {
        if (_languageContext.IsAdminRequest)
            return $"{nameof(ProductCategory)}:admin:list:{request.Page}:{request.PageSize}";

        var lang = _languageContext.CurrentLanguage ?? "default";
        return $"{nameof(ProductCategory)}:restapi:{lang}:list:{request.Page}:{request.PageSize}";
    }

    protected override IQueryable<ProductCategory> BuildQuery()
    {
        return base.BuildQuery().Include(x => x.Translations);
    }

    protected override ProductCategoryDto MapToDto(ProductCategory entity)
    {
        var dto = _mapper.Map<ProductCategoryDto>(entity);

        if (_languageContext.IsAdminRequest)
        {
            dto.Translations = _mapper.Map<List<ProductCategoryTranslationDto>>(entity.Translations);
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
                    dto.Slug = translation.Slug;
                    dto.MetaTitle = translation.MetaTitle;
                    dto.MetaDescription = translation.MetaDescription;
                }
            }
            dto.Translations = null;
        }

        return dto;
    }

    public override async Task<ApiResponse<ProductCategoryDto>> CreateAsync(CreateProductCategoryRequest request)
    {
        var result = await base.CreateAsync(request);

        if (request.Translations?.Count > 0 && result.Data is not null)
        {
            var entity = await _repository.Query()
                .Include(x => x.Translations)
                .FirstAsync(x => x.Id == result.Data.Id);

            foreach (var t in request.Translations)
            {
                var slug = string.IsNullOrWhiteSpace(t.Slug)
                    ? SlugHelper.GenerateSlug(t.Name)
                    : SlugHelper.GenerateSlug(t.Slug);

                entity.Translations.Add(new ProductCategoryTranslation
                {
                    EntityId = entity.Id,
                    LanguageCode = t.LanguageCode,
                    Name = t.Name,
                    Description = t.Description,
                    DescriptionShort = t.DescriptionShort,
                    Slug = slug,
                    MetaTitle = t.MetaTitle,
                    MetaDescription = t.MetaDescription
                });
            }

            await _repository.SaveChangesAsync();
            result.Data.Translations = _mapper.Map<List<ProductCategoryTranslationDto>>(entity.Translations);
        }

        return result;
    }

    public override async Task<ApiResponse<ProductCategoryDto>> UpdateAsync(Guid id, UpdateProductCategoryRequest request)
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
                    existing.Name = t.Name;
                    existing.Description = t.Description;
                    existing.DescriptionShort = t.DescriptionShort;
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

                    entity.Translations.Add(new ProductCategoryTranslation
                    {
                        EntityId = entity.Id,
                        LanguageCode = t.LanguageCode,
                        Name = t.Name,
                        Description = t.Description,
                        DescriptionShort = t.DescriptionShort,
                        Slug = slug,
                        MetaTitle = t.MetaTitle,
                        MetaDescription = t.MetaDescription
                    });
                }
            }

            await _repository.SaveChangesAsync();
            result.Data.Translations = _mapper.Map<List<ProductCategoryTranslationDto>>(entity.Translations);
        }

        return result;
    }
}
