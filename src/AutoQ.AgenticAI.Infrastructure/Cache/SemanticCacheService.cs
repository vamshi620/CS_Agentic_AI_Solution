using System.Text.Json;
using AutoQ.AgenticAI.Domain.Models;
using AutoQ.AgenticAI.Shared.Constants;
using StackExchange.Redis;

namespace AutoQ.AgenticAI.Infrastructure.Cache;

public interface ISemanticCacheService
{
    Task<AgentDecision?> TryGetAsync(string claimContextHash, float similarityThreshold = 0.96f, CancellationToken ct = default);
    Task SetAsync(string claimContextHash, AgentDecision decision, TimeSpan ttl, CancellationToken ct = default);
}

public sealed class SemanticCacheService(IConnectionMultiplexer redis) : ISemanticCacheService
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<AgentDecision?> TryGetAsync(string claimContextHash, float similarityThreshold = 0.96f, CancellationToken ct = default)
    {
        var key = $"{AutoQConstants.CacheKeys.SemanticPrefix}{claimContextHash}";
        var value = await _db.StringGetAsync(key);

        if (!value.HasValue) return null;
        
        var decision = JsonSerializer.Deserialize<AgentDecision>(value.ToString());
        if (decision is null) return null;

        // Mark as cached for telemetry
        decision.WasFromCache = true;
        return decision;
    }

    public async Task SetAsync(string claimContextHash, AgentDecision decision, TimeSpan ttl, CancellationToken ct = default)
    {
        var key = $"{AutoQConstants.CacheKeys.SemanticPrefix}{claimContextHash}";
        var json = JsonSerializer.Serialize(decision);
        await _db.StringSetAsync(key, json, ttl);
    }
}
