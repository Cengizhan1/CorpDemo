namespace NetStarter.Application.DTOs.Product;

public class ProductTranslationDto
{
    public string LanguageCode { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DescriptionShort { get; set; }
    public string? Specifications { get; set; }
    public string? Documentation { get; set; }
    public string? Slug { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}
