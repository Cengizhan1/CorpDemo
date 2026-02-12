using NetStarter.Application.DTOs.File;
using NetStarter.Application.DTOs.Gallery;
using NetStarter.Application.DTOs.Tag;

namespace NetStarter.Api.ViewModels.Admin;

public class GalleryFormViewModel
{
    public GalleryDto? Gallery { get; set; }
    public List<TagDto> Tags { get; set; } = [];
    public List<FileEntityDto> Files { get; set; } = [];
    public List<Guid> SelectedTagIds { get; set; } = [];
}
