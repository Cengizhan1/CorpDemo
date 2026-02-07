namespace NetStarter.Domain.Common;

public interface ICacheable
{
    static abstract int CacheExpirationMinutes { get; }
}
