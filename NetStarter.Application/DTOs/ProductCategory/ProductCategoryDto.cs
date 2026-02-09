namespace NetStarter.Application.DTOs.ProductCategory;

public class ProductCategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DescriptionShort { get; set; }
    public string? Icon { get; set; }
    public int DisplayOrder { get; set; }
    public string Slug { get; set; } = default!;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public List<ProductCategoryTranslationDto>? Translations { get; set; }
}
