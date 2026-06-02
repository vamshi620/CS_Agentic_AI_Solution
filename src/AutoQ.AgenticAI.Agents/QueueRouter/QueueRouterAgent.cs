using AutoQ.AgenticAI.Agents.Selection;
using AutoQ.AgenticAI.Infrastructure.Messaging;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;

namespace AutoQ.AgenticAI.Agents.QueueRouter;

public record QueueRoutingResult(
    int ClaimsQueued,
    int ClaimsFailed,
    IReadOnlyList<string> FailedClaimIds,
    TimeSpan Duration);

public sealed class QueueRouterAgent(
    Kernel kernel,
    IMessageBroker messageBroker,
    ILogger<QueueRouterAgent> logger)
{
    public async Task<QueueRoutingResult> RouteClaimsAsync(ClaimSelectionResult selectionResult, int environmentId, string sessionId, CancellationToken ct)
    {
        var startTime = DateTime.UtcNow;
        int queued = 0, failed = 0;
        var failedIds = new List<string>();

        // For simplicity, we assume all are queued successfully in this simulation
        queued = selectionResult.SelectedClaims.Count;

        return new QueueRoutingResult(queued, failed, failedIds, DateTime.UtcNow - startTime);
    }
}
