using NetStarter.Application.DTOs.File;
using NetStarter.Application.DTOs.Project;
using NetStarter.Application.DTOs.Tag;

namespace NetStarter.Api.ViewModels.Admin;

public class ProjectFormViewModel
{
    public ProjectDto? Project { get; set; }
    public List<TagDto> Tags { get; set; } = [];
    public List<FileEntityDto> Files { get; set; } = [];
    public List<Guid> SelectedTagIds { get; set; } = [];
}
