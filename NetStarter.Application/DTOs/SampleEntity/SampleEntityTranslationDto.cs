namespace NetStarter.Application.DTOs.SampleEntity;

public class SampleEntityTranslationDto
{
    public string LanguageCode { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? Slug { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}
