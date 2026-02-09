using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.SampleEntity;
using NetStarter.Application.Helpers;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;
using NetStarter.Domain.Interfaces;

namespace NetStarter.Application.Services;

public class SampleEntityService
    : CrudService<SampleEntity, SampleEntityDto, CreateSampleEntityRequest, UpdateSampleEntityRequest>,
      ISampleEntityService
{
    public SampleEntityService(
        IRepository<SampleEntity> repository,
        IMapper mapper,
        IServiceProvider serviceProvider,
        ILanguageContext languageContext)
        : base(repository, mapper, serviceProvider, languageContext) { }

    protected override string GetCacheKeyForEntity(Guid id)
    {
        if (_languageContext.IsAdminRequest)
            return $"{nameof(SampleEntity)}:admin:{id}";

        var lang = _languageContext.CurrentLanguage ?? "default";
        return $"{nameof(SampleEntity)}:restapi:{lang}:{id}";
    }

    protected override string GetCacheKeyForList(PaginationRequest request)
    {
        if (_languageContext.IsAdminRequest)
            return $"{nameof(SampleEntity)}:admin:list:{request.Page}:{request.PageSize}";

        var lang = _languageContext.CurrentLanguage ?? "default";
        return $"{nameof(SampleEntity)}:restapi:{lang}:list:{request.Page}:{request.PageSize}";
    }

    protected override IQueryable<SampleEntity> BuildQuery()
    {
        return base.BuildQuery().Include(x => x.Translations);
    }

    protected override SampleEntityDto MapToDto(SampleEntity entity)
    {
        var dto = _mapper.Map<SampleEntityDto>(entity);

        if (_languageContext.IsAdminRequest)
        {
            dto.Translations = _mapper.Map<List<SampleEntityTranslationDto>>(entity.Translations);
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
                    dto.Slug = translation.Slug;
                    dto.MetaTitle = translation.MetaTitle;
                    dto.MetaDescription = translation.MetaDescription;
                }
            }
            dto.Translations = null;
        }

        return dto;
    }

    public override async Task<ApiResponse<SampleEntityDto>> CreateAsync(CreateSampleEntityRequest request)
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

                entity.Translations.Add(new SampleEntityTranslation
                {
                    EntityId = entity.Id,
                    LanguageCode = t.LanguageCode,
                    Name = t.Name,
                    Description = t.Description,
                    Slug = slug,
                    MetaTitle = t.MetaTitle,
                    MetaDescription = t.MetaDescription
                });
            }

            await _repository.SaveChangesAsync();
            result.Data.Translations = _mapper.Map<List<SampleEntityTranslationDto>>(entity.Translations);
        }

        return result;
    }

    public override async Task<ApiResponse<SampleEntityDto>> UpdateAsync(Guid id, UpdateSampleEntityRequest request)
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

                    entity.Translations.Add(new SampleEntityTranslation
                    {
                        EntityId = entity.Id,
                        LanguageCode = t.LanguageCode,
                        Name = t.Name,
                        Description = t.Description,
                        Slug = slug,
                        MetaTitle = t.MetaTitle,
                        MetaDescription = t.MetaDescription
                    });
                }
            }

            await _repository.SaveChangesAsync();
            result.Data.Translations = _mapper.Map<List<SampleEntityTranslationDto>>(entity.Translations);
        }

        return result;
    }
}
