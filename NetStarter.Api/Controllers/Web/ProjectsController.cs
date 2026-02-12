using Microsoft.AspNetCore.Mvc;
using NetStarter.Api.ViewModels;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Enums;

namespace NetStarter.Api.Controllers.Web;

public class ProjectsController : Controller
{
    private readonly IProjectService _projectService;
    private readonly ITagService _tagService;

    public ProjectsController(IProjectService projectService, ITagService tagService)
    {
        _projectService = projectService;
        _tagService = tagService;
    }

    public async Task<IActionResult> Index(Guid? tagId, int page = 1)
    {
        var tagsResult = await _tagService.GetByModuleAsync(ModuleType.Project);

        PaginatedResult<Application.DTOs.Project.ProjectDto> projects;

        if (tagId.HasValue)
        {
            var tagProjects = await _projectService.GetByTagAsync(tagId.Value);
            projects = new PaginatedResult<Application.DTOs.Project.ProjectDto>
            {
                Items = tagProjects.Data ?? [],
                TotalCount = tagProjects.Data?.Count ?? 0,
                Page = 1,
                PageSize = 50
            };
        }
        else
        {
            var result = await _projectService.GetAllAsync(new PaginationRequest { Page = page, PageSize = 12 });
            projects = result.Data ?? new PaginatedResult<Application.DTOs.Project.ProjectDto>();
        }

        var model = new ProjectsViewModel
        {
            Tags = tagsResult.Data ?? [],
            Projects = projects,
            SelectedTagId = tagId
        };

        ViewData["Title"] = "Projeler";
        return View(model);
    }
}
