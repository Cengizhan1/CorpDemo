using NetStarter.Domain.Common;

namespace NetStarter.Domain.Entities;

public class ProductCategoryTranslation : BaseTranslation
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DescriptionShort { get; set; }

    public string Slug { get; set; } = default!;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public ProductCategory Entity { get; set; } = default!;
}
