using NetStarter.Domain.Common;

namespace NetStarter.Domain.Entities;

public class ProjectTranslation : BaseTranslation
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DescriptionShort { get; set; }

    public string Slug { get; set; } = default!;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public Project Entity { get; set; } = default!;
}
