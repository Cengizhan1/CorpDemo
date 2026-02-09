namespace NetStarter.Application.DTOs.ProductCategory;

public class CreateProductCategoryRequest
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DescriptionShort { get; set; }
    public string? Icon { get; set; }
    public int DisplayOrder { get; set; }
    public string? Slug { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public List<ProductCategoryTranslationDto>? Translations { get; set; }
}
