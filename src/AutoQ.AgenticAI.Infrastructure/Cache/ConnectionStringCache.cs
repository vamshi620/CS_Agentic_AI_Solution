using System.Text.Json;
using AutoQ.AgenticAI.Domain.Models;
using AutoQ.AgenticAI.Shared.Constants;
using StackExchange.Redis;

namespace AutoQ.AgenticAI.Infrastructure.Cache;

public interface IConnectionStringCache
{
    Task<EnvironmentDatabase?> GetAsync(int envId, string dbName);
    Task SetAsync(int envId, string dbName, EnvironmentDatabase db, TimeSpan ttl);
}

public sealed class ConnectionStringCache(IConnectionMultiplexer redis) : IConnectionStringCache
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<EnvironmentDatabase?> GetAsync(int envId, string dbName)
    {
        var key = $"{AutoQConstants.CacheKeys.EnvDbPrefix}{envId}:db:{dbName.ToLowerInvariant()}";
        var value = await _db.StringGetAsync(key);

        if (!value.HasValue) return null;
        
        return JsonSerializer.Deserialize<EnvironmentDatabase>(value.ToString());
    }

    public async Task SetAsync(int envId, string dbName, EnvironmentDatabase db, TimeSpan ttl)
    {
        var key = $"{AutoQConstants.CacheKeys.EnvDbPrefix}{envId}:db:{dbName.ToLowerInvariant()}";
        var json = JsonSerializer.Serialize(db);
        await _db.StringSetAsync(key, json, ttl);
    }
}
