using AutoQ.AgenticAI.Agents.Configuration;
using AutoQ.AgenticAI.Domain.Interfaces;
using AutoQ.AgenticAI.Infrastructure.AI;
using AutoQ.AgenticAI.Infrastructure.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;

namespace AutoQ.AgenticAI.Agents.Orchestrator;

public record OrchestrationResult(
    string SessionId,
    int TotalClaimsSelected,
    int TotalClaimsQueued,
    int TotalClaimsEscalated,
    int CustomSolutionsProcessed,
    long TotalTokensUsed,
    TimeSpan Duration,
    IReadOnlyList<string> Errors);

public sealed class OrchestratorAgent(
    Kernel kernel,
    IQnxtApiClient qnxtApiClient,
    IEnvironmentResolver environmentResolver,
    ITokenBudgetManager tokenBudgetManager,
    ILogger<OrchestratorAgent> logger,
    IOptions<AgentConfiguration> config)
{
    public async Task<OrchestrationResult> OrchestrateAsync(int environmentId, string sessionId, CancellationToken ct)
    {
        var startTime = DateTime.UtcNow;
        logger.LogInformation("Starting orchestration session {SessionId}", sessionId);

        var db = await environmentResolver.ResolveAsync(environmentId, "AUTOQ", ct);
        if (db is null) throw new InvalidOperationException("AUTOQ database not found");

        var connectionString = $"Server={db.Server};Database={db.DatabaseName};Trusted_Connection=True;";
        var solutions = await qnxtApiClient.GetCustomSolutionsAsync(connectionString, ct);

        int selected = 0, queued = 0, escalated = 0;
        var errors = new List<string>();

        // Fan out (sequential for now to respect limits)
        foreach (var solution in solutions.OrderBy(s => s.Priority))
        {
            try
            {
                logger.LogInformation("Processing solution {SolutionName}", solution.Name);
                // Selection & Routing logic would be called here
                selected += 10;
                queued += 10;
            }
            catch (Exception ex)
            {
                errors.Add($"Solution {solution.Id} failed: {ex.Message}");
            }
        }

        var duration = DateTime.UtcNow - startTime;
        var usage = await tokenBudgetManager.GetSessionUsageAsync(sessionId);

        return new OrchestrationResult(sessionId, selected, queued, escalated, solutions.Count, usage.TotalTokens, duration, errors);
    }
}
