using System.ComponentModel;
using System.Text.Json;
using AutoQ.AgenticAI.Domain.Interfaces;
using AutoQ.AgenticAI.Infrastructure.Http;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;

namespace AutoQ.AgenticAI.Plugins;

[Description("Executes QNXT stored procedures via the AutoQ API")]
public sealed class QnxtApiPlugin(
    IQnxtApiClient qnxtClient, 
    IEnvironmentResolver envResolver, 
    ILogger<QnxtApiPlugin> logger)
{
    [KernelFunction, Description("Executes the selection stored procedure for a custom solution and returns eligible claims as JSON")]
    public async Task<string> ExecuteSelectionAsync(
        [Description("Environment ID")] int environmentId,
        [Description("Database name to query")] string databaseName,
        [Description("Selection stored procedure name")] string storedProcedureName,
        [Description("Maximum number of claims to return")] int maxClaims,
        CancellationToken cancellationToken = default)
    {
        var db = await envResolver.ResolveAsync(environmentId, databaseName, cancellationToken);
        if (db is null) return JsonSerializer.Serialize(new { error = "Database not found" });

        // Build a connection string (in real app, use a secure builder)
        var connectionString = $"Server={db.Server};Database={db.DatabaseName};Trusted_Connection=True;TrustServerCertificate=True;";

        var parameters = new Dictionary<string, object?> { ["@MaxClaims"] = maxClaims };
        var results = await qnxtClient.ExecuteSelectionSpAsync(storedProcedureName, connectionString, parameters, cancellationToken);
        
        return JsonSerializer.Serialize(results);
    }

    [KernelFunction, Description("Executes the processing stored procedure for a specific claim")]
    public async Task<string> ExecuteProcessingAsync(
        [Description("Environment ID")] int environmentId, 
        [Description("Database name to execute against")] string databaseName, 
        [Description("Processing stored procedure name")] string storedProcedureName,
        [Description("Claim ID")] string claimId, 
        [Description("Outcome Code")] string outcomeCode, 
        [Description("Outcome Reason")] string outcomeReason, 
        CancellationToken ct = default)
    {
        var db = await envResolver.ResolveAsync(environmentId, databaseName, ct);
        if (db is null) return JsonSerializer.Serialize(new { error = "Database not found" });

        var connectionString = $"Server={db.Server};Database={db.DatabaseName};Trusted_Connection=True;TrustServerCertificate=True;";
        var parameters = new Dictionary<string, object?> { ["@OutcomeCode"] = outcomeCode, ["@OutcomeReason"] = outcomeReason };
        
        var result = await qnxtClient.ExecuteProcessingSpAsync(storedProcedureName, connectionString, claimId, parameters, ct);
        return JsonSerializer.Serialize(result);
    }

    [KernelFunction, Description("Retrieves all active custom solutions configured in AutoQ")]
    public async Task<string> GetCustomSolutionsAsync(
        [Description("Environment ID")] int environmentId, 
        CancellationToken ct = default)
    {
        var db = await envResolver.ResolveAsync(environmentId, "AUTOQ", ct);
        if (db is null) return JsonSerializer.Serialize(new { error = "AUTOQ Database not found" });

        var connectionString = $"Server={db.Server};Database={db.DatabaseName};Trusted_Connection=True;TrustServerCertificate=True;";
        var solutions = await qnxtClient.GetCustomSolutionsAsync(connectionString, ct);
        
        return JsonSerializer.Serialize(solutions);
    }
}
