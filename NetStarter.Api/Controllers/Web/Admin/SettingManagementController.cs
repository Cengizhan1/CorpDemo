using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Setting;
using NetStarter.Application.Interfaces;

namespace NetStarter.Api.Controllers.Web.Admin;

[Area("Admin")]
[Authorize(AuthenticationSchemes = "AdminScheme")]
[Route("admin/[controller]")]
public class SettingManagementController : Controller
{
    private readonly ISettingService _settingService;

    public SettingManagementController(ISettingService settingService)
    {
        _settingService = settingService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var result = await _settingService.GetAllAsync(new PaginationRequest { Page = page, PageSize = 20 });
        ViewData["Title"] = "Ayarlar";
        return View(result.Data ?? new PaginatedResult<SettingDto>());
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        ViewData["Title"] = "Yeni Ayar";
        return View(new CreateSettingRequest());
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateSettingRequest request)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Yeni Ayar";
            return View(request);
        }

        var result = await _settingService.CreateAsync(request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Ayar oluşturulurken hata oluştu.";
            ViewData["Title"] = "Yeni Ayar";
            return View(request);
        }

        TempData["Success"] = "Ayar başarıyla oluşturuldu.";
        return RedirectToAction("Index");
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _settingService.GetByIdAsync(id);
        if (result.Data == null) return NotFound();

        var model = new UpdateSettingRequest
        {
            Value = result.Data.Value,
            Group = result.Data.Group,
            Description = result.Data.Description
        };

        ViewData["Title"] = "Ayar Düzenle";
        ViewData["EntityId"] = id;
        ViewData["SettingKey"] = result.Data.Key;
        return View(model);
    }

    [HttpPost("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, UpdateSettingRequest request)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Ayar Düzenle";
            ViewData["EntityId"] = id;
            return View(request);
        }

        var result = await _settingService.UpdateAsync(id, request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Ayar güncellenirken hata oluştu.";
            ViewData["Title"] = "Ayar Düzenle";
            ViewData["EntityId"] = id;
            return View(request);
        }

        TempData["Success"] = "Ayar başarıyla güncellendi.";
        return RedirectToAction("Index");
    }

    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _settingService.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "Ayar başarıyla silindi." : "Ayar silinirken hata oluştu.";
        return RedirectToAction("Index");
    }
}
