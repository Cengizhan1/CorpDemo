using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetStarter.Api.ViewModels.Admin;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Project;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Enums;

namespace NetStarter.Api.Controllers.Web.Admin;

[Area("Admin")]
[Authorize(AuthenticationSchemes = "AdminScheme")]
[Route("admin/[controller]")]
public class ProjectManagementController : Controller
{
    private readonly IProjectService _projectService;
    private readonly ITagService _tagService;
    private readonly IFileService _fileService;

    public ProjectManagementController(
        IProjectService projectService,
        ITagService tagService,
        IFileService fileService)
    {
        _projectService = projectService;
        _tagService = tagService;
        _fileService = fileService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var result = await _projectService.GetAllAsync(new PaginationRequest { Page = page, PageSize = 20 });
        ViewData["Title"] = "Projeler";
        return View(result.Data ?? new PaginatedResult<ProjectDto>());
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        var model = await BuildFormAsync();
        ViewData["Title"] = "Yeni Proje";
        return View(model);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateProjectRequest request, List<Guid> SelectedTagIds)
    {
        if (!ModelState.IsValid)
        {
            var model = await BuildFormAsync();
            ViewData["Title"] = "Yeni Proje";
            return View(model);
        }

        request.TagIds = SelectedTagIds;
        var result = await _projectService.CreateAsync(request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Proje oluşturulurken hata oluştu.";
            var model = await BuildFormAsync();
            ViewData["Title"] = "Yeni Proje";
            return View(model);
        }

        TempData["Success"] = "Proje başarıyla oluşturuldu.";
        return RedirectToAction("Index");
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _projectService.GetByIdAsync(id);
        if (result.Data == null) return NotFound();

        var model = await BuildFormAsync();
        model.Project = result.Data;
        model.SelectedTagIds = result.Data.Tags?.Select(t => t.Id).ToList() ?? [];

        ViewData["Title"] = "Proje Düzenle";
        ViewData["EntityId"] = id;
        return View(model);
    }

    [HttpPost("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, UpdateProjectRequest request, List<Guid> SelectedTagIds)
    {
        if (!ModelState.IsValid)
        {
            var model = await BuildFormAsync();
            ViewData["Title"] = "Proje Düzenle";
            ViewData["EntityId"] = id;
            return View(model);
        }

        request.TagIds = SelectedTagIds;
        var result = await _projectService.UpdateAsync(id, request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Proje güncellenirken hata oluştu.";
            var model = await BuildFormAsync();
            ViewData["Title"] = "Proje Düzenle";
            ViewData["EntityId"] = id;
            return View(model);
        }

        TempData["Success"] = "Proje başarıyla güncellendi.";
        return RedirectToAction("Index");
    }

    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _projectService.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "Proje başarıyla silindi." : "Proje silinirken hata oluştu.";
        return RedirectToAction("Index");
    }

    private async Task<ProjectFormViewModel> BuildFormAsync()
    {
        var tags = await _tagService.GetByModuleAsync(ModuleType.Project);
        var files = await _fileService.GetAllAsync(new PaginationRequest { Page = 1, PageSize = 50 });

        return new ProjectFormViewModel
        {
            Tags = tags.Data ?? [],
            Files = files.Data?.Items ?? []
        };
    }
}
