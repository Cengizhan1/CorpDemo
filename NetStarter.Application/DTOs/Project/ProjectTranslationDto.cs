namespace NetStarter.Application.DTOs.Project;

public class ProjectTranslationDto
{
    public string LanguageCode { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DescriptionShort { get; set; }
    public string? Slug { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}
