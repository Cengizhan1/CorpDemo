using System.Text.Json;
using Microsoft.Extensions.Options;
using NetStarter.Application.Interfaces;
using NetStarter.Application.Settings;
using StackExchange.Redis;

namespace NetStarter.Infrastructure.Services;

public class RedisCacheService : ICacheService
{
    private readonly IDatabase _database;
    private readonly IConnectionMultiplexer _connection;
    private readonly string _instanceName;

    public RedisCacheService(
        IConnectionMultiplexer connection,
        IOptions<CacheSettings> settings)
    {
        _connection = connection;
        _database = connection.GetDatabase();
        _instanceName = settings.Value.InstanceName;
    }

    private string GetFullKey(string key) => $"{_instanceName}{key}";

    public async Task<T?> GetAsync<T>(string key)
    {
        var value = await _database.StringGetAsync(GetFullKey(key));
        if (value.IsNullOrEmpty) return default;
        return JsonSerializer.Deserialize<T>((string)value!);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
    {
        var json = JsonSerializer.Serialize(value);
        var fullKey = GetFullKey(key);
        await _database.StringSetAsync(fullKey, json);
        if (expiration.HasValue)
            await _database.KeyExpireAsync(fullKey, expiration.Value);
    }

    public async Task RemoveAsync(string key)
    {
        await _database.KeyDeleteAsync(GetFullKey(key));
    }

    public async Task RemoveByPrefixAsync(string prefix)
    {
        var fullPrefix = GetFullKey(prefix);
        var endpoints = _connection.GetEndPoints();
        foreach (var endpoint in endpoints)
        {
            var server = _connection.GetServer(endpoint);
            var keys = server.Keys(pattern: $"{fullPrefix}*").ToArray();
            if (keys.Length > 0)
                await _database.KeyDeleteAsync(keys);
        }
    }
}
