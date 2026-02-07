using NetStarter.Domain.Common;

namespace NetStarter.Domain.Entities;

public class SampleEntityTranslation : BaseTranslation
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }

    public string Slug { get; set; } = default!;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public SampleEntity Entity { get; set; } = default!;
}
