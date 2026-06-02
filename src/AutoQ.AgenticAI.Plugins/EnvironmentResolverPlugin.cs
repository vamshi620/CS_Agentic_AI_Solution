using System.ComponentModel;
using System.Text.Json;
using AutoQ.AgenticAI.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;

namespace AutoQ.AgenticAI.Plugins;

[Description("Resolves QNXT environment database connection information")]
public sealed class EnvironmentResolverPlugin(
    IEnvironmentResolver resolver, 
    ILogger<EnvironmentResolverPlugin> logger)
{
    [KernelFunction, Description("Gets the database connection info for a specific database name within an environment")]
    public async Task<string> GetDatabaseConnectionAsync(
        [Description("The QNXT environment ID")] int environmentId,
        [Description("The database name (e.g., PLANDATA, AUTOQ, QENTERPRISE)")] string databaseName,
        CancellationToken cancellationToken = default)
    {
        var db = await resolver.ResolveAsync(environmentId, databaseName, cancellationToken);
        if (db is null)
        {
            logger.LogWarning("Database {DbName} not found in environment {EnvId}", databaseName, environmentId);
            return JsonSerializer.Serialize(new { error = $"Database {databaseName} not found." });
        }

        return JsonSerializer.Serialize(new { server = db.Server, databaseName = db.DatabaseName });
    }

    [KernelFunction, Description("Lists all available databases for an environment")]
    public async Task<string> ListEnvironmentDatabasesAsync(
        [Description("The QNXT environment ID")] int environmentId, 
        CancellationToken ct = default)
    {
        var dbs = await resolver.ResolveAllAsync(environmentId, ct);
        return JsonSerializer.Serialize(dbs.Select(d => d.Name));
    }
}
