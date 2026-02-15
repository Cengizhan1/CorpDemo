using Microsoft.AspNetCore.Mvc;
using NetStarter.Api.ViewModels;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Enums;

namespace NetStarter.Api.Controllers;

public class ProjectsController : Controller
{
    private readonly IProjectService _projectService;
    private readonly ITagService _tagService;

    public ProjectsController(IProjectService projectService, ITagService tagService)
    {
        _projectService = projectService;
        _tagService = tagService;
    }

    public async Task<IActionResult> Index([FromQuery] PaginationRequest pagination, Guid? tagId)
    {
        var tagsResult = await _tagService.GetByModuleAsync(ModuleType.Project);
        var result = await _projectService.GetAllAsync(pagination, tagId);

        var model = new ProjectsViewModel
        {
            Tags = tagsResult.Data ?? [],
            Projects = result.Data ?? new PaginatedResult<Application.DTOs.Project.ProjectDto>(),
            SelectedTagId = tagId
        };

        ViewData["Title"] = "Projeler";
        return View(model);
    }
}
