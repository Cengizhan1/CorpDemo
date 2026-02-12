using NetStarter.Application.DTOs.Project;

namespace NetStarter.Api.ViewModels;

public class HomeViewModel
{
    public List<ProjectDto> RecentProjects { get; set; } = [];
}
