using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetStarter.Api.ViewModels.Admin;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Gallery;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Enums;

namespace NetStarter.Api.Controllers.Web.Admin;

[Area("Admin")]
[Authorize(AuthenticationSchemes = "AdminScheme")]
[Route("admin/[controller]")]
public class GalleryManagementController : Controller
{
    private readonly IGalleryService _galleryService;
    private readonly ITagService _tagService;
    private readonly IFileService _fileService;

    public GalleryManagementController(
        IGalleryService galleryService,
        ITagService tagService,
        IFileService fileService)
    {
        _galleryService = galleryService;
        _tagService = tagService;
        _fileService = fileService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var result = await _galleryService.GetAllAsync(new PaginationRequest { Page = page, PageSize = 20 });
        ViewData["Title"] = "Galeri";
        return View(result.Data ?? new PaginatedResult<GalleryDto>());
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        var model = await BuildFormAsync();
        ViewData["Title"] = "Yeni Galeri Öğesi";
        return View(model);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateGalleryRequest request, List<Guid> SelectedTagIds)
    {
        if (!ModelState.IsValid)
        {
            var model = await BuildFormAsync();
            ViewData["Title"] = "Yeni Galeri Öğesi";
            return View(model);
        }

        request.TagIds = SelectedTagIds;
        var result = await _galleryService.CreateAsync(request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Galeri öğesi oluşturulurken hata oluştu.";
            var model = await BuildFormAsync();
            ViewData["Title"] = "Yeni Galeri Öğesi";
            return View(model);
        }

        TempData["Success"] = "Galeri öğesi başarıyla oluşturuldu.";
        return RedirectToAction("Index");
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _galleryService.GetByIdAsync(id);
        if (result.Data == null) return NotFound();

        var model = await BuildFormAsync();
        model.Gallery = result.Data;
        model.SelectedTagIds = result.Data.Tags?.Select(t => t.Id).ToList() ?? [];

        ViewData["Title"] = "Galeri Öğesi Düzenle";
        ViewData["EntityId"] = id;
        return View(model);
    }

    [HttpPost("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, UpdateGalleryRequest request, List<Guid> SelectedTagIds)
    {
        if (!ModelState.IsValid)
        {
            var model = await BuildFormAsync();
            ViewData["Title"] = "Galeri Öğesi Düzenle";
            ViewData["EntityId"] = id;
            return View(model);
        }

        request.TagIds = SelectedTagIds;
        var result = await _galleryService.UpdateAsync(id, request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Galeri öğesi güncellenirken hata oluştu.";
            var model = await BuildFormAsync();
            ViewData["Title"] = "Galeri Öğesi Düzenle";
            ViewData["EntityId"] = id;
            return View(model);
        }

        TempData["Success"] = "Galeri öğesi başarıyla güncellendi.";
        return RedirectToAction("Index");
    }

    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _galleryService.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "Galeri öğesi başarıyla silindi." : "Galeri öğesi silinirken hata oluştu.";
        return RedirectToAction("Index");
    }

    private async Task<GalleryFormViewModel> BuildFormAsync()
    {
        var tags = await _tagService.GetByModuleAsync(ModuleType.Gallery);
        var files = await _fileService.GetAllAsync(new PaginationRequest { Page = 1, PageSize = 50 });

        return new GalleryFormViewModel
        {
            Tags = tags.Data ?? [],
            Files = files.Data?.Items ?? []
        };
    }
}
