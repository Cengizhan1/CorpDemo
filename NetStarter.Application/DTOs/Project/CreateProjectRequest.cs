namespace NetStarter.Application.DTOs.Project;

public class CreateProjectRequest
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DescriptionShort { get; set; }
    public int DisplayOrder { get; set; }
    public string? Slug { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public Guid? ImageId { get; set; }

    public List<Guid>? ImageIds { get; set; }
    public List<Guid>? TagIds { get; set; }
    public List<ProjectTranslationDto>? Translations { get; set; }
}
