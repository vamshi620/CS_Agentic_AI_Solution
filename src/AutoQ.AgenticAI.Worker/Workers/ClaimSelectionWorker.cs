using AutoQ.AgenticAI.Agents.Orchestrator;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AutoQ.AgenticAI.Worker.Workers;

public sealed class ClaimSelectionWorker(
    OrchestratorAgent orchestrator,
    IConfiguration config,
    ILogger<ClaimSelectionWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Claim Selection Worker starting.");
        var environmentId = config.GetValue<int>("EnvironmentId", 307); // Default to the test envId

        // Simulating a scheduled run (e.g., every hour)
        var timer = new PeriodicTimer(TimeSpan.FromHours(1));

        try
        {
            // Initial run on startup
            await RunOrchestrationAsync(environmentId, stoppingToken);

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await RunOrchestrationAsync(environmentId, stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Claim Selection Worker stopping.");
        }
    }

    private async Task RunOrchestrationAsync(int environmentId, CancellationToken ct)
    {
        var sessionId = Guid.NewGuid().ToString();
        try
        {
            var result = await orchestrator.OrchestrateAsync(environmentId, sessionId, ct);
            logger.LogInformation("Orchestration {SessionId} completed. Selected: {Count}, Tokens: {Tokens}", 
                sessionId, result.TotalClaimsSelected, result.TotalTokensUsed);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during orchestration {SessionId}", sessionId);
        }
    }
}
