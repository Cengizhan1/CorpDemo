using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Project;
using NetStarter.Application.DTOs.Tag;

namespace NetStarter.Api.ViewModels;

public class ProjectsViewModel
{
    public List<TagDto> Tags { get; set; } = [];
    public PaginatedResult<ProjectDto> Projects { get; set; } = new();
    public Guid? SelectedTagId { get; set; }
}
