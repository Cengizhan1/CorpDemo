namespace NetStarter.Application.DTOs.Product;

public class CreateProductRequest
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DescriptionShort { get; set; }
    public decimal Price { get; set; }
    public string? Specifications { get; set; }
    public string? Documentation { get; set; }
    public int DisplayOrder { get; set; }
    public string? Slug { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public Guid CategoryId { get; set; }
    public Guid? ImageId { get; set; }
    public Guid? PdfId { get; set; }

    public List<Guid>? ImageIds { get; set; }
    public List<Guid>? TagIds { get; set; }
    public List<ProductTranslationDto>? Translations { get; set; }
}
