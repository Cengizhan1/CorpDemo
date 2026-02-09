using NetStarter.Domain.Common;

namespace NetStarter.Domain.Entities;

public class Project : BaseEntity,
    ITranslatable<ProjectTranslation>,
    ISeoable,
    ICacheable,
    ISortable
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? DescriptionShort { get; set; }
    public int DisplayOrder { get; set; }

    public string Slug { get; set; } = default!;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }

    public Guid? ImageId { get; set; }
    public FileEntity? Image { get; set; }

    public ICollection<ProjectTranslation> Translations { get; set; } = [];
    public ICollection<ProjectImage> Images { get; set; } = [];
    public ICollection<ProjectTag> Tags { get; set; } = [];

    public static int CacheExpirationMinutes => 30;
}
