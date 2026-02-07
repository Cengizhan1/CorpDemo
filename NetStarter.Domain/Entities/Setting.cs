using NetStarter.Domain.Common;

namespace NetStarter.Domain.Entities;

public class Setting : BaseEntity, ITranslatable<SettingTranslation>, ICacheable
{
    public string Key { get; set; } = default!;
    public string Value { get; set; } = default!;
    public string Group { get; set; } = default!;
    public string? Description { get; set; }

    public ICollection<SettingTranslation> Translations { get; set; } = [];

    public static int CacheExpirationMinutes => 120;
}
