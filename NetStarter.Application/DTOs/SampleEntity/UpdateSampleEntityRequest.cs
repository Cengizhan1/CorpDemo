namespace NetStarter.Application.DTOs.SampleEntity;

public class UpdateSampleEntityRequest
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public string? Slug { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public List<SampleEntityTranslationDto>? Translations { get; set; }
}
