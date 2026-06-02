using System.Text.Json;
using AutoQ.AgenticAI.Shared.Telemetry;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;

namespace AutoQ.AgenticAI.Infrastructure.AI;

public interface ITokenBudgetManager
{
    Task RecordUsageAsync(string agentName, string sessionId, int promptTokens, int completionTokens, string modelTier);
    Task<SessionTokenUsage> GetSessionUsageAsync(string sessionId);
    Task<bool> IsWithinBudgetAsync(string sessionId, int estimatedTokens);
    Task ResetSessionAsync(string sessionId);
}

public sealed record SessionTokenUsage(int TotalTokens, Dictionary<string, int> ByAgent, bool IsExceeded);

public sealed class TokenBudgetManager(
    IConnectionMultiplexer redis,
    IConfiguration config,
    AutoQMetrics metrics) : ITokenBudgetManager
{
    private readonly IDatabase _db = redis.GetDatabase();
    private readonly int _maxTokensPerSession = config.GetValue<int>("AI:MaxTokensPerSession", 50000);
    private readonly int _maxTokensPerAgent = config.GetValue<int>("AI:MaxTokensPerAgent", 10000);

    public async Task RecordUsageAsync(string agentName, string sessionId, int promptTokens, int completionTokens, string modelTier)
    {
        var total = promptTokens + completionTokens;
        var key = $"autoq:budget:{sessionId}";
        var agentKey = $"{key}:{agentName}";

        await _db.StringIncrementAsync(key, total);
        await _db.StringIncrementAsync(agentKey, total);
        await _db.KeyExpireAsync(key, TimeSpan.FromMinutes(30));
        await _db.KeyExpireAsync(agentKey, TimeSpan.FromMinutes(30));

        metrics.RecordTokensUsed(agentName, modelTier, total);
    }

    public async Task<SessionTokenUsage> GetSessionUsageAsync(string sessionId)
    {
        var key = $"autoq:budget:{sessionId}";
        var total = (int)await _db.StringGetAsync(key);
        return new SessionTokenUsage(total, new Dictionary<string, int>(), total > _maxTokensPerSession);
    }

    public async Task<bool> IsWithinBudgetAsync(string sessionId, int estimatedTokens)
    {
        var key = $"autoq:budget:{sessionId}";
        var current = (int)await _db.StringGetAsync(key);
        
        if (current + estimatedTokens > _maxTokensPerSession)
        {
            metrics.RecordTokenBudgetExceeded();
            throw new TokenBudgetExceededException(sessionId, "Unknown", current, _maxTokensPerSession);
        }

        return true;
    }

    public async Task ResetSessionAsync(string sessionId)
    {
        // Redis keys expire automatically, but we can delete manually if needed
        await _db.KeyDeleteAsync($"autoq:budget:{sessionId}");
    }
}
