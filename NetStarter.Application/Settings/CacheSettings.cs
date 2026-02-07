namespace NetStarter.Application.Settings;

public class CacheSettings
{
    public const string SectionName = "CacheSettings";
    public string ConnectionString { get; set; } = "localhost:6379";
    public string InstanceName { get; set; } = "NetStarter:";
    public int DefaultExpirationMinutes { get; set; } = 30;
}
