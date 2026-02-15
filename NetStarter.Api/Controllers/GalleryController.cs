using Microsoft.AspNetCore.Mvc;
using NetStarter.Api.ViewModels;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Enums;

namespace NetStarter.Api.Controllers;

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
    public async Task<IActionResult> Index([FromQuery] PaginationRequest pagination, Guid? tagId)
    {
        var tagsResult = await _tagService.GetByModuleAsync(ModuleType.Gallery);
        var result = await _galleryService.GetAllAsync(pagination, tagId);

        var model = new GalleryViewModel
        {
            Tags = tagsResult.Data ?? [],
            Items = result.Data ?? new PaginatedResult<Application.DTOs.Gallery.GalleryDto>(),
            SelectedTagId = tagId
        };

        ViewData["Title"] = "Galeri";
        return View(model);
    }
}
