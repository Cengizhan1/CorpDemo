using Microsoft.AspNetCore.Mvc;
using NetStarter.Api.ViewModels;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Enums;

namespace NetStarter.Api.Controllers.Web;

[Route("[controller]")]
public class GalleryController : Controller
{
    private readonly IGalleryService _galleryService;
    private readonly ITagService _tagService;

    public GalleryController(IGalleryService galleryService, ITagService tagService)
    {
        _galleryService = galleryService;
        _tagService = tagService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(Guid? tagId, int page = 1)
    {
        var tagsResult = await _tagService.GetByModuleAsync(ModuleType.Gallery);

        PaginatedResult<Application.DTOs.Gallery.GalleryDto> items;

        if (tagId.HasValue)
        {
            var tagItems = await _galleryService.GetByTagAsync(tagId.Value);
            items = new PaginatedResult<Application.DTOs.Gallery.GalleryDto>
            {
                Items = tagItems.Data ?? [],
                TotalCount = tagItems.Data?.Count ?? 0,
                Page = 1,
                PageSize = 50
            };
        }
        else
        {
            var result = await _galleryService.GetAllAsync(new PaginationRequest { Page = page, PageSize = 12 });
            items = result.Data ?? new PaginatedResult<Application.DTOs.Gallery.GalleryDto>();
        }

        var model = new GalleryViewModel
        {
            Tags = tagsResult.Data ?? [],
            Items = items,
            SelectedTagId = tagId
        };

        ViewData["Title"] = "Galeri";
        return View(model);
    }
}
