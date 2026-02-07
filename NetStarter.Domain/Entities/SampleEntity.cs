using NetStarter.Domain.Common;

namespace NetStarter.Domain.Entities;

public class SampleEntity : BaseEntity, ITranslatable<SampleEntityTranslation>, ICacheable, ISortable, ISeoable
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }

    public int DisplayOrder { get; set; }

    public string Slug { get; set; } = default!;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public ICollection<SampleEntityTranslation> Translations { get; set; } = [];

    public static int CacheExpirationMinutes => 15;
}
