using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.File;
using NetStarter.Application.Interfaces;

namespace NetStarter.Api.Controllers.Web.Admin;

[Area("Admin")]
[Authorize(AuthenticationSchemes = "AdminScheme")]
[Route("admin/[controller]")]
public class FileManagementController : Controller
{
    private readonly IFileService _fileService;

    public FileManagementController(IFileService fileService)
    {
        _fileService = fileService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var result = await _fileService.GetAllAsync(new PaginationRequest { Page = page, PageSize = 20 });
        ViewData["Title"] = "Dosyalar";
        return View(result.Data ?? new PaginatedResult<FileEntityDto>());
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "Lütfen bir dosya seçin.";
            return RedirectToAction("Index");
        }

        var result = await _fileService.UploadAsync(file);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "Dosya başarıyla yüklendi." : "Dosya yüklenirken hata oluştu.";
        return RedirectToAction("Index");
    }

    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _fileService.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "Dosya başarıyla silindi." : "Dosya silinirken hata oluştu.";
        return RedirectToAction("Index");
    }
}
