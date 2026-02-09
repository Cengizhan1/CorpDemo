using NetStarter.Domain.Common;

namespace NetStarter.Domain.Entities;

public class Product : BaseEntity,
    ITranslatable<ProductTranslation>,
    ISeoable,
    ICacheable,
    ISortable
{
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

    public Guid CategoryId { get; set; }
    public ProductCategory Category { get; set; } = default!;

    public Guid? ImageId { get; set; }
    public FileEntity? Image { get; set; }

    public Guid? PdfId { get; set; }
    public FileEntity? Pdf { get; set; }

    public ICollection<ProductTranslation> Translations { get; set; } = [];
    public ICollection<ProductImage> Images { get; set; } = [];
    public ICollection<ProductTag> Tags { get; set; } = [];

    public static int CacheExpirationMinutes => 30;
}
