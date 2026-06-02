using AutoQ.AgenticAI.Agents.Orchestrator;
using AutoQ.AgenticAI.Agents.Processing;
using AutoQ.AgenticAI.Agents.Selection;
using AutoQ.AgenticAI.Shared.Telemetry;
using AutoQ.AgenticAI.Domain.Models;
using Microsoft.Extensions.Logging;

namespace AutoQ.AgenticAI.Agents.Audit;

public sealed class AuditAgent(AutoQMetrics metrics, ILogger<AuditAgent> logger)
{
    public void RecordSelectionDecision(ClaimSelectionResult result)
    {
        metrics.RecordProcessingDuration(result.Duration.TotalMilliseconds);
    }

    public void RecordProcessingDecision(ProcessingResult result)
    {
        metrics.RecordClaimProcessed(result.OutcomeCode);
        if (result.RequiresHumanReview) metrics.RecordClaimEscalated();
    }

    public void RecordOrchestrationRun(OrchestrationResult result)
    {
        logger.LogInformation("Orchestration completed. Selected: {Selected}, Duration: {Duration}", result.TotalClaimsSelected, result.Duration);
    }

    public void RecordTokenUsage(string agentName, string modelTier, int tokens)
    {
        metrics.RecordTokensUsed(agentName, modelTier, tokens);
    }
}
