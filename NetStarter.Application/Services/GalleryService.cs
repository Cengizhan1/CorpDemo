using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.File;
using NetStarter.Application.DTOs.Gallery;
using NetStarter.Application.DTOs.Tag;
using NetStarter.Application.Helpers;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;
using NetStarter.Domain.Exceptions;
using NetStarter.Domain.Interfaces;

namespace NetStarter.Application.Services;

public class GalleryService
    : CrudService<Gallery, GalleryDto, CreateGalleryRequest, UpdateGalleryRequest>,
      IGalleryService
{
    public GalleryService(
        IRepository<Gallery> repository,
        IMapper mapper,
        IServiceProvider serviceProvider,
        ILanguageContext languageContext)
        : base(repository, mapper, serviceProvider, languageContext) { }

    protected override string GetCacheKeyForEntity(Guid id)
    {
        if (_languageContext.IsAdminRequest)
            return $"{nameof(Gallery)}:admin:{id}";

        var lang = _languageContext.CurrentLanguage ?? "default";
        return $"{nameof(Gallery)}:restapi:{lang}:{id}";
    }

    protected override string GetCacheKeyForList(PaginationRequest request)
    {
        if (_languageContext.IsAdminRequest)
            return $"{nameof(Gallery)}:admin:list:{request.Page}:{request.PageSize}";

        var lang = _languageContext.CurrentLanguage ?? "default";
        return $"{nameof(Gallery)}:restapi:{lang}:list:{request.Page}:{request.PageSize}";
    }

    protected override IQueryable<Gallery> BuildQuery()
    {
        return base.BuildQuery()
            .Include(x => x.Translations)
            .Include(x => x.Image)
            .Include(x => x.Images).ThenInclude(i => i.FileEntity)
            .Include(x => x.Tags).ThenInclude(t => t.Tag);
    }

    protected override GalleryDto MapToDto(Gallery entity)
    {
        var dto = _mapper.Map<GalleryDto>(entity);

        dto.Image = entity.Image is not null ? _mapper.Map<FileEntityDto>(entity.Image) : null;

        dto.Images = entity.Images?
            .OrderBy(x => x.DisplayOrder)
            .Select(x => new GalleryImageDto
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
            dto.Translations = _mapper.Map<List<GalleryTranslationDto>>(entity.Translations);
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

    public async Task<ApiResponse<GalleryDto>> GetBySlugAsync(string slug)
    {
        var entity = await BuildQuery().FirstOrDefaultAsync(x => x.Slug == slug)
            ?? throw new NotFoundException(nameof(Gallery), slug);

        return ApiResponse<GalleryDto>.Succeed(MapToDto(entity));
    }

    public async Task<ApiResponse<PaginatedResult<GalleryDto>>> GetAllAsync(
        PaginationRequest request, Guid? tagId)
    {
        var query = BuildQuery().AsQueryable();

        if (tagId.HasValue)
            query = query.Where(x => x.Tags.Any(t => t.TagId == tagId.Value));

        var orderedQuery = query
            .OrderByDescending(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedDate);

        var totalCount = await orderedQuery.CountAsync();

        var items = await orderedQuery
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var result = new PaginatedResult<GalleryDto>
        {
            Items = items.Select(MapToDto).ToList(),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };

        return ApiResponse<PaginatedResult<GalleryDto>>.Succeed(result);
    }

    public override Task<ApiResponse<PaginatedResult<GalleryDto>>> GetAllAsync(PaginationRequest request)
        => GetAllAsync(request, null);

    public override async Task<ApiResponse<GalleryDto>> CreateAsync(CreateGalleryRequest request)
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

                entity.Translations.Add(new GalleryTranslation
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

        if (request.ImageIds?.Count > 0)
        {
            var order = 0;
            foreach (var imageId in request.ImageIds)
            {
                entity.Images.Add(new GalleryImage
                {
                    GalleryId = entity.Id,
                    FileEntityId = imageId,
                    DisplayOrder = order++
                });
            }
        }

        if (request.TagIds?.Count > 0)
        {
            foreach (var tagId in request.TagIds)
            {
                entity.Tags.Add(new GalleryTag
                {
                    GalleryId = entity.Id,
                    TagId = tagId
                });
            }
        }

        await _repository.SaveChangesAsync();

        var updatedEntity = await BuildQuery().FirstAsync(x => x.Id == entity.Id);
        return ApiResponse<GalleryDto>.Succeed(MapToDto(updatedEntity), 201, "Galeri oluşturuldu.");
    }

    public override async Task<ApiResponse<GalleryDto>> UpdateAsync(Guid id, UpdateGalleryRequest request)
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

                    entity.Translations.Add(new GalleryTranslation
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
        }

        if (request.ImageIds is not null)
        {
            entity.Images.Clear();
            var order = 0;
            foreach (var imageId in request.ImageIds)
            {
                entity.Images.Add(new GalleryImage
                {
                    GalleryId = entity.Id,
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
                entity.Tags.Add(new GalleryTag
                {
                    GalleryId = entity.Id,
                    TagId = tagId
                });
            }
        }

        await _repository.SaveChangesAsync();

        var updatedEntity = await BuildQuery().FirstAsync(x => x.Id == entity.Id);
        return ApiResponse<GalleryDto>.Succeed(MapToDto(updatedEntity), message: "Galeri güncellendi.");
    }
}
