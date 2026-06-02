namespace AutoQ.AgenticAI.Domain.Models;

/// <summary>Claim type classification.</summary>
public enum ClaimType { Medical, Dental, Pharmacy, Vision }

/// <summary>Priority level for queue processing order.</summary>
public enum ClaimPriority { Low = 1, Medium = 2, High = 3, Critical = 4 }

/// <summary>Lifecycle status of a claim within the AutoQ agentic pipeline.</summary>
public enum ClaimStatus
{
    Pending,
    InQueue,
    Processing,
    Processed,
    Escalated,
    Failed
}

/// <summary>
/// Represents a QNXT pended claim eligible for automated processing via AutoQ.
/// Claims are sourced from the QNXT PLANDATA database via the Selection SP.
/// </summary>
public sealed class Claim
{
    /// <summary>Unique claim identifier from QNXT (TCN or claim key).</summary>
    public required string ClaimId { get; init; }

    /// <summary>Human-readable claim number.</summary>
    public required string ClaimNumber { get; init; }

    /// <summary>Type of healthcare claim.</summary>
    public ClaimType ClaimType { get; init; }

    /// <summary>QNXT member ID.</summary>
    public required string MemberId { get; init; }

    /// <summary>QNXT provider ID.</summary>
    public required string ProviderId { get; init; }

    /// <summary>Group/employer group ID.</summary>
    public required string GroupId { get; init; }

    /// <summary>Plan ID / benefit plan identifier.</summary>
    public required string PlanId { get; init; }

    /// <summary>First date of service.</summary>
    public DateOnly ServiceDateFrom { get; init; }

    /// <summary>Last date of service.</summary>
    public DateOnly ServiceDateTo { get; init; }

    /// <summary>Date the claim was received by the payer.</summary>
    public DateOnly ReceivedDate { get; init; }

    /// <summary>Total billed amount by the provider.</summary>
    public decimal TotalBilledAmount { get; init; }

    /// <summary>Total allowed amount (contract rate), if pre-calculated.</summary>
    public decimal TotalAllowedAmount { get; init; }

    /// <summary>ICD-10 diagnosis codes on the claim.</summary>
    public IReadOnlyList<string> DiagnosisCodes { get; init; } = [];

    /// <summary>CPT/HCPCS procedure codes on the claim.</summary>
    public IReadOnlyList<string> ProcedureCodes { get; init; } = [];

    /// <summary>QNXT pend reason code (e.g., "AUTH_REQUIRED", "DUPLICATE", "CODING_ERROR").</summary>
    public required string PendReasonCode { get; init; }

    /// <summary>Human-readable description of the pend reason.</summary>
    public string PendReasonDescription { get; init; } = string.Empty;

    /// <summary>Line of business (e.g., "Commercial", "Medicare", "Medicaid").</summary>
    public string LineOfBusiness { get; init; } = string.Empty;

    /// <summary>Processing priority assigned by the Queue Router Agent.</summary>
    public ClaimPriority Priority { get; init; } = ClaimPriority.Medium;

    /// <summary>Current lifecycle status within the AutoQ agentic pipeline.</summary>
    public ClaimStatus Status { get; init; } = ClaimStatus.Pending;

    /// <summary>ID of the Custom Solution this claim is assigned to.</summary>
    public Guid? CustomSolutionId { get; init; }

    /// <summary>Number of processing attempts (for retry tracking).</summary>
    public int ProcessingAttempts { get; init; }

    /// <summary>Last modification timestamp (UTC).</summary>
    public DateTime LastModifiedUtc { get; init; } = DateTime.UtcNow;

    /// <summary>Produces a compact, anonymized string for logging (no PII).</summary>
    public string ToLogString() =>
        $"Claim[{ClaimId}, Type={ClaimType}, Pend={PendReasonCode}, Amount={TotalBilledAmount:C}, Priority={Priority}]";
}

/// <summary>
/// A batch of claims grouped for a specific Custom Solution run.
/// </summary>
public sealed record ClaimBatch(
    IReadOnlyList<Claim> Claims,
    Guid                 BatchId,
    string               CustomSolutionId,
    DateTime             CreatedUtc)
{
    /// <summary>Total billed amount across all claims in the batch.</summary>
    public decimal TotalBilledAmount => Claims.Sum(c => c.TotalBilledAmount);
}
