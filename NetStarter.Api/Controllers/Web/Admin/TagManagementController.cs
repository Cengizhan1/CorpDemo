using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Tag;
using NetStarter.Application.Interfaces;

namespace NetStarter.Api.Controllers.Web.Admin;

[Area("Admin")]
[Authorize(AuthenticationSchemes = "AdminScheme")]
[Route("admin/[controller]")]
public class TagManagementController : Controller
{
    private readonly ITagService _tagService;

    public TagManagementController(ITagService tagService)
    {
        _tagService = tagService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var result = await _tagService.GetAllAsync(new PaginationRequest { Page = page, PageSize = 20 });
        ViewData["Title"] = "Etiketler";
        return View(result.Data ?? new PaginatedResult<TagDto>());
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        ViewData["Title"] = "Yeni Etiket";
        return View(new CreateTagRequest());
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateTagRequest request)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Yeni Etiket";
            return View(request);
        }

        var result = await _tagService.CreateAsync(request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Etiket oluşturulurken hata oluştu.";
            ViewData["Title"] = "Yeni Etiket";
            return View(request);
        }

        TempData["Success"] = "Etiket başarıyla oluşturuldu.";
        return RedirectToAction("Index");
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _tagService.GetByIdAsync(id);
        if (result.Data == null) return NotFound();

        var model = new UpdateTagRequest
        {
            Name = result.Data.Name,
            Slug = result.Data.Slug,
            ModuleType = result.Data.ModuleType
        };

        ViewData["Title"] = "Etiket Düzenle";
        ViewData["EntityId"] = id;
        return View(model);
    }

    [HttpPost("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, UpdateTagRequest request)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Etiket Düzenle";
            ViewData["EntityId"] = id;
            return View(request);
        }

        var result = await _tagService.UpdateAsync(id, request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Etiket güncellenirken hata oluştu.";
            ViewData["Title"] = "Etiket Düzenle";
            ViewData["EntityId"] = id;
            return View(request);
        }

        TempData["Success"] = "Etiket başarıyla güncellendi.";
        return RedirectToAction("Index");
    }

    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _tagService.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "Etiket başarıyla silindi." : "Etiket silinirken hata oluştu.";
        return RedirectToAction("Index");
    }
}
