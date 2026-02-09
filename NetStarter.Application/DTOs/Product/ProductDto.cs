using NetStarter.Application.DTOs.File;
using NetStarter.Application.DTOs.ProductCategory;
using NetStarter.Application.DTOs.Tag;

namespace NetStarter.Application.DTOs.Product;

public class ProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DescriptionShort { get; set; }
    public decimal Price { get; set; }
    public string? Specifications { get; set; }
    public string? Documentation { get; set; }
    public int DisplayOrder { get; set; }
    public string Slug { get; set; } = default!;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }

    public Guid CategoryId { get; set; }
    public ProductCategoryDto? Category { get; set; }

    public Guid? ImageId { get; set; }
    public FileEntityDto? Image { get; set; }

    public Guid? PdfId { get; set; }
    public FileEntityDto? Pdf { get; set; }

    public List<ProductImageDto>? Images { get; set; }
    public List<TagDto>? Tags { get; set; }
    public List<ProductTranslationDto>? Translations { get; set; }
}
