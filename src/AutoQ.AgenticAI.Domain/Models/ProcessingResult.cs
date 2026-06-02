namespace AutoQ.AgenticAI.Domain.Models;

/// <summary>
/// Represents the final outcome of processing an AutoQ claim.
/// This result drives the execution of the QNXT Processing SP.
/// </summary>
public sealed class ProcessingResult
{
    /// <summary>Unique identifier for this processing attempt.</summary>
    public required Guid ResultId { get; init; }

    /// <summary>The QNXT claim identifier.</summary>
    public required string ClaimId { get; init; }

    /// <summary>The Custom Solution applied to the claim.</summary>
    public required Guid CustomSolutionId { get; init; }

    /// <summary>The high-level outcome (e.g., "APPROVED", "DENIED", "PENDED", "ESCALATED").</summary>
    public required string OutcomeCode { get; init; }

    /// <summary>Detailed reason for the outcome code.</summary>
    public required string OutcomeReason { get; init; }

    /// <summary>Any adjudication notes to append to the claim history.</summary>
    public string AdjudicationNotes { get; init; } = string.Empty;

    /// <summary>True if the claim was fully processed by rules/AI without human intervention.</summary>
    public required bool WasAutoAdjudicated { get; init; }

    /// <summary>True if the claim requires human review (escaped the automation loop).</summary>
    public required bool RequiresHumanReview { get; init; }

    /// <summary>Specific fields and values that the Processing SP should update.</summary>
    public Dictionary<string, string> UpdatedFields { get; init; } = [];

    /// <summary>When the claim processing completed (UTC).</summary>
    public DateTime ProcessedUtc { get; init; } = DateTime.UtcNow;

    /// <summary>The underlying AI decision that drove this result (if applicable).</summary>
    public AgentDecision? AgentDecision { get; init; }
}
