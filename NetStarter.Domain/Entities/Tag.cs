using NetStarter.Domain.Common;
using NetStarter.Domain.Enums;

namespace NetStarter.Domain.Entities;

public class Tag : BaseEntity, ITranslatable<TagTranslation>, ICacheable
{
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public ModuleType ModuleType { get; set; }

    public ICollection<TagTranslation> Translations { get; set; } = [];

    public static int CacheExpirationMinutes => 60;
}
