using NetStarter.Domain.Common;

namespace NetStarter.Domain.Entities;

public class ProductCategory : BaseEntity,
    ITranslatable<ProductCategoryTranslation>,
    ISeoable,
    ICacheable,
    ISortable
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DescriptionShort { get; set; }
    public string? Icon { get; set; }
    public int DisplayOrder { get; set; }

    public string Slug { get; set; } = default!;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public ICollection<ProductCategoryTranslation> Translations { get; set; } = [];
    public ICollection<Product> Products { get; set; } = [];

    public static int CacheExpirationMinutes => 60;
}
