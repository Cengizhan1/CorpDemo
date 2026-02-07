using NetStarter.Domain.Common;

namespace NetStarter.Domain.Entities;

public class Language : BaseEntity, ICacheable
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;

    public static int CacheExpirationMinutes => 60;
}
