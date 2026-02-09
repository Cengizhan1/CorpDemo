using NetStarter.Domain.Common;

namespace NetStarter.Domain.Entities;

public class ProductTranslation : BaseTranslation
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DescriptionShort { get; set; }
    public string? Specifications { get; set; }
    public string? Documentation { get; set; }

    public string Slug { get; set; } = default!;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public Product Entity { get; set; } = default!;
}
