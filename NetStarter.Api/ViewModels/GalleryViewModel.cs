using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Gallery;
using NetStarter.Application.DTOs.Tag;

namespace NetStarter.Api.ViewModels;

public class GalleryViewModel
{
    public List<TagDto> Tags { get; set; } = [];
    public PaginatedResult<GalleryDto> Items { get; set; } = new();
    public Guid? SelectedTagId { get; set; }
}
