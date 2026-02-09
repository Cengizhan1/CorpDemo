using Microsoft.AspNetCore.Mvc;
using NetStarter.Application.DTOs.Gallery;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;

namespace NetStarter.Api.Controllers.RestApi;

public class GalleryController
    : RestApiReadController<Gallery, GalleryDto, CreateGalleryRequest, UpdateGalleryRequest>
{
    private readonly IGalleryService _galleryService;

    public GalleryController(IGalleryService service) : base(service)
    {
        _galleryService = service;
    }

    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var result = await _galleryService.GetBySlugAsync(slug);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("tag/{tagId:guid}")]
    public async Task<IActionResult> GetByTag(Guid tagId)
    {
        var result = await _galleryService.GetByTagAsync(tagId);
        return StatusCode(result.StatusCode, result);
    }
}
