using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Language;
using NetStarter.Application.Interfaces;

namespace NetStarter.Api.Controllers.Web.Admin;

[Area("Admin")]
[Authorize(AuthenticationSchemes = "AdminScheme")]
[Route("admin/[controller]")]
public class LanguageManagementController : Controller
{
    private readonly ILanguageService _languageService;

    public LanguageManagementController(ILanguageService languageService)
    {
        _languageService = languageService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var result = await _languageService.GetAllAsync(new PaginationRequest { Page = page, PageSize = 20 });
        ViewData["Title"] = "Diller";
        return View(result.Data ?? new PaginatedResult<LanguageDto>());
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        ViewData["Title"] = "Yeni Dil";
        return View(new CreateLanguageRequest());
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateLanguageRequest request)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Yeni Dil";
            return View(request);
        }

        var result = await _languageService.CreateAsync(request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Dil oluşturulurken hata oluştu.";
            ViewData["Title"] = "Yeni Dil";
            return View(request);
        }

        TempData["Success"] = "Dil başarıyla oluşturuldu.";
        return RedirectToAction("Index");
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _languageService.GetByIdAsync(id);
        if (result.Data == null) return NotFound();

        var model = new UpdateLanguageRequest
        {
            Code = result.Data.Code,
            Name = result.Data.Name,
            IsDefault = result.Data.IsDefault,
            IsActive = result.Data.IsActive
        };

        ViewData["Title"] = "Dil Düzenle";
        ViewData["EntityId"] = id;
        return View(model);
    }

    [HttpPost("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, UpdateLanguageRequest request)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Dil Düzenle";
            ViewData["EntityId"] = id;
            return View(request);
        }

        var result = await _languageService.UpdateAsync(id, request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Dil güncellenirken hata oluştu.";
            ViewData["Title"] = "Dil Düzenle";
            ViewData["EntityId"] = id;
            return View(request);
        }

        TempData["Success"] = "Dil başarıyla güncellendi.";
        return RedirectToAction("Index");
    }

    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _languageService.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "Dil başarıyla silindi." : "Dil silinirken hata oluştu.";
        return RedirectToAction("Index");
    }
}
