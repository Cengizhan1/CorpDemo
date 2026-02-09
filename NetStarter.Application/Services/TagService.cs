using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Tag;
using NetStarter.Application.Helpers;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;
using NetStarter.Domain.Enums;
using NetStarter.Domain.Interfaces;

namespace NetStarter.Application.Services;

public class TagService
    : CrudService<Tag, TagDto, CreateTagRequest, UpdateTagRequest>,
      ITagService
{
    public TagService(
        IRepository<Tag> repository,
        IMapper mapper,
        IServiceProvider serviceProvider,
        ILanguageContext languageContext)
        : base(repository, mapper, serviceProvider, languageContext) { }

    protected override IQueryable<Tag> BuildQuery()
    {
        return base.BuildQuery().Include(x => x.Translations);
    }

    protected override TagDto MapToDto(Tag entity)
    {
        var dto = _mapper.Map<TagDto>(entity);

        if (_languageContext.IsAdminRequest)
        {
            dto.Translations = _mapper.Map<List<TagTranslationDto>>(entity.Translations);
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
                }
            }
            dto.Translations = null;
        }

        return dto;
    }

    public async Task<ApiResponse<List<TagDto>>> GetByModuleAsync(ModuleType moduleType)
    {
        var entities = await BuildQuery()
            .Where(x => x.ModuleType == moduleType)
            .OrderBy(x => x.Name)
            .ToListAsync();

        var dtos = entities.Select(MapToDto).ToList();

        return ApiResponse<List<TagDto>>.Succeed(dtos);
    }

    public override async Task<ApiResponse<TagDto>> CreateAsync(CreateTagRequest request)
    {
        var result = await base.CreateAsync(request);

        if (request.Translations?.Count > 0 && result.Data is not null)
        {
            var entity = await _repository.Query()
                .Include(x => x.Translations)
                .FirstAsync(x => x.Id == result.Data.Id);

            foreach (var t in request.Translations)
            {
                entity.Translations.Add(new TagTranslation
                {
                    EntityId = entity.Id,
                    LanguageCode = t.LanguageCode,
                    Name = t.Name
                });
            }

            await _repository.SaveChangesAsync();
            result.Data.Translations = _mapper.Map<List<TagTranslationDto>>(entity.Translations);
        }

        return result;
    }

    public override async Task<ApiResponse<TagDto>> UpdateAsync(Guid id, UpdateTagRequest request)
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
                }
                else
                {
                    entity.Translations.Add(new TagTranslation
                    {
                        EntityId = entity.Id,
                        LanguageCode = t.LanguageCode,
                        Name = t.Name
                    });
                }
            }

            await _repository.SaveChangesAsync();
            result.Data.Translations = _mapper.Map<List<TagTranslationDto>>(entity.Translations);
        }

        return result;
    }
}
