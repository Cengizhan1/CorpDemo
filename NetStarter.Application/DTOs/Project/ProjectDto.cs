using NetStarter.Application.DTOs.File;
using NetStarter.Application.DTOs.Tag;

namespace NetStarter.Application.DTOs.Project;

public class ProjectDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DescriptionShort { get; set; }
    public int DisplayOrder { get; set; }
    public string Slug { get; set; } = default!;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }

    public Guid? ImageId { get; set; }
    public FileEntityDto? Image { get; set; }

    public List<ProjectImageDto>? Images { get; set; }
    public List<TagDto>? Tags { get; set; }
    public List<ProjectTranslationDto>? Translations { get; set; }
}
