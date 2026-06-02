namespace AutoQ.AgenticAI.Domain.Models;

/// <summary>
/// Represents a claim entry placed into an Azure Service Bus queue for processing.
/// </summary>
public sealed class QueueEntry
{
    /// <summary>Unique identifier for this queue entry.</summary>
    public required Guid EntryId { get; init; }

    /// <summary>The QNXT claim identifier.</summary>
    public required string ClaimId { get; init; }

    /// <summary>The Custom Solution this claim was selected for.</summary>
    public required Guid CustomSolutionId { get; init; }

    /// <summary>Name of the Custom Solution.</summary>
    public required string CustomSolutionName { get; init; }

    /// <summary>Processing priority assigned to this entry.</summary>
    public required ClaimPriority Priority { get; init; }

    /// <summary>When the claim was enqueued (UTC).</summary>
    public DateTime EnqueuedUtc { get; init; } = DateTime.UtcNow;

    /// <summary>The QNXT Environment ID where the claim originated.</summary>
    public required int EnvironmentId { get; init; }

    /// <summary>The source database name (e.g., "PLANDATA").</summary>
    public required string SourceDatabaseName { get; init; }

    /// <summary>The Service Bus topic this was sent to.</summary>
    public required string TargetServiceBusTopic { get; init; }

    /// <summary>Value used for Service Bus topic subscription filters (usually the CustomSolutionId).</summary>
    public required string SubscriptionFilterValue { get; init; }

    /// <summary>Additional routing metadata.</summary>
    public Dictionary<string, string> Metadata { get; init; } = [];
}
