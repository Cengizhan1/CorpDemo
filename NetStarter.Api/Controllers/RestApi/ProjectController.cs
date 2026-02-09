using Microsoft.AspNetCore.Mvc;
using NetStarter.Application.DTOs.Project;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;

namespace NetStarter.Api.Controllers.RestApi;

public class ProjectController
    : RestApiReadController<Project, ProjectDto, CreateProjectRequest, UpdateProjectRequest>
{
    private readonly IProjectService _projectService;

    public ProjectController(IProjectService service) : base(service)
    {
        _projectService = service;
    }

    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var result = await _projectService.GetBySlugAsync(slug);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("tag/{tagId:guid}")]
    public async Task<IActionResult> GetByTag(Guid tagId)
    {
        var result = await _projectService.GetByTagAsync(tagId);
        return StatusCode(result.StatusCode, result);
    }
}
