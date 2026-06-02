using System.Diagnostics;
using AutoQ.AgenticAI.Shared.Constants;

namespace AutoQ.AgenticAI.Shared.Telemetry;

public static class AutoQActivitySource
{
    private static readonly ActivitySource Source = new(AutoQConstants.TelemetryNames.ActivitySourceName);

    public static Activity? StartAgentActivity(string agentName, string modelTier)
    {
        var activity = Source.StartActivity($"Agent Execution: {agentName}");
        activity?.SetTag("agent.name", agentName);
        activity?.SetTag("model.tier", modelTier);
        return activity;
    }

    public static Activity? StartSelectionActivity(string customSolutionId)
    {
        var activity = Source.StartActivity("Selection Process");
        activity?.SetTag("custom_solution.id", customSolutionId);
        return activity;
    }

    public static Activity? StartProcessingActivity(string claimId, string customSolutionId)
    {
        var activity = Source.StartActivity("Processing Process");
        activity?.SetTag("claim.id", claimId);
        activity?.SetTag("custom_solution.id", customSolutionId);
        return activity;
    }
}
