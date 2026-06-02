using AutoQ.AgenticAI.Domain.Interfaces;
using AutoQ.AgenticAI.Domain.Models;
using AutoQ.AgenticAI.Infrastructure.Cache;
using AutoQ.AgenticAI.Infrastructure.Http;
using Microsoft.Extensions.Logging;

namespace AutoQ.AgenticAI.Infrastructure.Services;

public sealed class EnvironmentResolverService(
    EnvironmentApiClient apiClient,
    IConnectionStringCache cache,
    ILogger<EnvironmentResolverService> logger) : IEnvironmentResolver
{
    private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(10);

    public async Task<EnvironmentDatabase?> ResolveAsync(int environmentId, string databaseName, CancellationToken ct)
    {
        var cached = await cache.GetAsync(environmentId, databaseName);
        if (cached is not null) return cached;

        logger.LogInformation("Cache miss for env {EnvId} db {DbName}. Calling API.", environmentId, databaseName);
        
        var allDbs = await ResolveAllAsync(environmentId, ct);
        
        return allDbs.FirstOrDefault(d => string.Equals(d.Name, databaseName, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IReadOnlyList<EnvironmentDatabase>> ResolveAllAsync(int environmentId, CancellationToken ct)
    {
        var response = await apiClient.GetEnvironmentDatabasesAsync(environmentId, ct);
        
        // Populate cache with all results
        foreach (var db in response.Results)
        {
            await cache.SetAsync(environmentId, db.Name, db, DefaultTtl);
        }

        return response.Results;
    }
}
