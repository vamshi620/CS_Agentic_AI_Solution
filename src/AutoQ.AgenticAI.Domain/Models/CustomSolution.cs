namespace AutoQ.AgenticAI.Domain.Models;

/// <summary>
/// Hints the AI tier to use for a Custom Solution's processing.
/// Maps directly to model routing complexity scores 1–3.
/// </summary>
public enum ModelComplexityHint
{
    /// <summary>Score 1 — Use GPT-4o-mini. Simple rule-based logic, low dollar amounts.</summary>
    Simple   = 1,

    /// <summary>Score 2 — Use GPT-4o-mini. Standard adjudication with moderate complexity.</summary>
    Standard = 2,

    /// <summary>Score 3 — Use GPT-4o. Complex multi-condition logic, high dollar amounts, exceptions.</summary>
    Complex  = 3
}

/// <summary>
/// Represents an AutoQ Custom Solution configured in the AUTOQ database config tables.
/// Each Custom Solution defines selection criteria (which claims to pick) and
/// processing rules (what to do with selected claims).
/// </summary>
public sealed class CustomSolution
{
    /// <summary>Unique identifier for this Custom Solution (from tbl_CustomSolution.Id).</summary>
    public required Guid Id { get; init; }

    /// <summary>Display name of the Custom Solution (e.g., "High Dollar Claims", "Auth Required").</summary>
    public required string Name { get; init; }

    /// <summary>Optional description of the Custom Solution's business purpose.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Whether this Custom Solution is active and should be executed during a run.</summary>
    public bool IsActive { get; init; } = true;

    /// <summary>
    /// Name of the stored procedure that selects eligible claims from the QNXT database.
    /// Example: "usp_AutoQ_Selection_HighDollar"
    /// </summary>
    public required string SelectionSpName { get; init; }

    /// <summary>
    /// Name of the stored procedure that applies adjudication logic to a selected claim.
    /// Example: "usp_AutoQ_Processing_HighDollar"
    /// </summary>
    public required string ProcessingSpName { get; init; }

    /// <summary>
    /// The QNXT database name (e.g., "PLANDATA", "AUTOQ") against which the Selection SP runs.
    /// Resolved to a full EnvironmentDatabase via the Environment API.
    /// </summary>
    public required string SelectionDatabaseName { get; init; }

    /// <summary>
    /// The QNXT database name against which the Processing SP runs.
    /// Often the same as SelectionDatabaseName but may differ.
    /// </summary>
    public required string ProcessingDatabaseName { get; init; }

    /// <summary>
    /// Key-value selection criteria loaded from tbl_CustomSolutionCriteria.
    /// Used by the Selection Agent to determine claim eligibility.
    /// Example: { "LineOfBusiness": "Commercial", "MinAmount": "1000" }
    /// </summary>
    public Dictionary<string, string> SelectionCriteria { get; init; } = [];

    /// <summary>
    /// Key-value processing rules loaded from tbl_CustomSolutionCriteria (rule type).
    /// Used by the Processing Agent's deterministic rule engine before invoking LLM.
    /// Example: { "OutcomeIfDuplicate": "DENIED", "RequireAuthAbove": "5000" }
    /// </summary>
    public Dictionary<string, string> ProcessingRules { get; init; } = [];

    /// <summary>Maximum number of claims to select per orchestration run. Prevents runaway batches.</summary>
    public int MaxClaimsPerRun { get; init; } = 500;

    /// <summary>Execution priority order — lower numbers run first when multiple solutions are active.</summary>
    public int Priority { get; init; } = 100;

    /// <summary>
    /// Hints which AI model tier to use for this solution.
    /// Controls the ModelRouter's complexity scoring baseline.
    /// </summary>
    public ModelComplexityHint ModelComplexityHint { get; init; } = ModelComplexityHint.Standard;

    /// <summary>
    /// If true, when the AI agent fails to produce a confident decision, the system
    /// falls back to executing the Processing SP with default parameters.
    /// If false, the claim is escalated to the manual review queue.
    /// </summary>
    public bool FallbackToSpOnAiFailure { get; init; } = true;

    /// <summary>
    /// Azure Service Bus queue name for claims that require human intervention.
    /// Example: "autoq-manual-review-highdollar"
    /// </summary>
    public string ManualReviewQueueName { get; init; } = "autoq-manual-review";

    /// <summary>UTC timestamp when this Custom Solution was created in the config DB.</summary>
    public DateTime CreatedUtc { get; init; }

    /// <summary>UTC timestamp of the last update to this Custom Solution.</summary>
    public DateTime UpdatedUtc { get; init; }

    /// <inheritdoc />
    public override string ToString() =>
        $"CustomSolution[{Id:N}, Name={Name}, Active={IsActive}, SelectionSP={SelectionSpName}]";
}
