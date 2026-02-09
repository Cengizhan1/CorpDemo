using NetStarter.Domain.Common;

namespace NetStarter.Domain.Entities;

public class TagTranslation : BaseTranslation
{
    public string Name { get; set; } = default!;

    public Tag Entity { get; set; } = default!;
}
