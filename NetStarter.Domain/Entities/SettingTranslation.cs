using NetStarter.Domain.Common;

namespace NetStarter.Domain.Entities;

public class SettingTranslation : BaseTranslation
{
    public string Value { get; set; } = default!;

    public Setting Entity { get; set; } = default!;
}
