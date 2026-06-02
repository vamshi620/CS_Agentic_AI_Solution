using System.ComponentModel;
using System.Text.Json;
using AutoQ.AgenticAI.Domain.Models;
using AutoQ.AgenticAI.Infrastructure.Messaging;
using AutoQ.AgenticAI.Shared.Constants;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;

namespace AutoQ.AgenticAI.Plugins;

[Description("Manages the AutoQ claims processing queue")]
public sealed class ServiceBusPlugin(
    IMessageBroker messageBroker, 
    ILogger<ServiceBusPlugin> logger)
{
    [KernelFunction, Description("Enqueues a claim for processing in the specified custom solution queue")]
    public async Task<string> EnqueueClaimAsync(
        [Description("Claim ID to enqueue")] string claimId,
        [Description("Custom solution GUID")] string customSolutionId,
        [Description("Priority level: Low, Medium, High, Critical")] string priorityStr,
        [Description("Environment ID")] int environmentId,
        CancellationToken ct = default)
    {
        if (!Enum.TryParse<ClaimPriority>(priorityStr, out var priority))
            priority = ClaimPriority.Medium;

        var entry = new QueueEntry
        {
            EntryId = Guid.NewGuid(),
            ClaimId = claimId,
            CustomSolutionId = Guid.Parse(customSolutionId),
            CustomSolutionName = "Unknown", // Would normally be looked up
            Priority = priority,
            EnvironmentId = environmentId,
            SourceDatabaseName = "PLANDATA",
            TargetServiceBusTopic = AutoQConstants.ServiceBusNames.ClaimsTopic,
            SubscriptionFilterValue = customSolutionId
        };

        await messageBroker.EnqueueClaimAsync(entry, ct);
        
        logger.LogInformation("Enqueued claim {ClaimId} for solution {SolutionId}", claimId, customSolutionId);
        return JsonSerializer.Serialize(new { success = true, entryId = entry.EntryId });
    }

    [KernelFunction, Description("Sends a claim to the manual review queue for human intervention")]
    public async Task<string> SendToManualReviewAsync(
        [Description("Claim ID")] string claimId, 
        [Description("Custom solution GUID")] string customSolutionId, 
        [Description("Reason for escalation")] string reason, 
        CancellationToken ct = default)
    {
        await messageBroker.EnqueueToManualReviewAsync(claimId, customSolutionId, reason, ct);
        logger.LogInformation("Escalated claim {ClaimId} to manual review", claimId);
        return JsonSerializer.Serialize(new { success = true, status = "ESCALATED" });
    }
}
