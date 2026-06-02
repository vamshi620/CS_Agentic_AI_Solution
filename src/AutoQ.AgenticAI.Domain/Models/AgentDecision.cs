using System.Text.Json.Serialization;

namespace AutoQ.AgenticAI.Domain.Models;

/// <summary>Type of decision made by the AI agent.</summary>
public enum AgentDecisionType
{
    ClaimSelected,
    ClaimSkipped,
    ClaimQueued,
    ClaimProcessed,
    ClaimEscalated,
    ClaimFailed
}

/// <summary>Tracks OpenAI token usage for a single decision/request.</summary>
public sealed record TokenUsage(
    int PromptTokens,
    int CompletionTokens,
    int TotalTokens,
    string ModelTier);

/// <summary>
/// Represents a structured decision made by an AI agent (Selection, Processing, or Routing).
/// Used for audit logging, observability, and caching.
/// </summary>
public sealed class AgentDecision
{
    /// <summary>Unique identifier for the decision record.</summary>
    public required Guid DecisionId { get; init; }

    /// <summary>Name of the agent that made the decision (e.g., "SelectionAgent").</summary>
    public required string AgentName { get; init; }

    /// <summary>The ID of the claim this decision relates to (if applicable).</summary>
    public string? ClaimId { get; init; }

    /// <summary>The batch ID if this was part of a batch decision.</summary>
    public Guid? BatchId { get; init; }

    /// <summary>The type of decision made.</summary>
    public required AgentDecisionType DecisionType { get; init; }

    /// <summary>The brief reasoning provided by the AI (max ~500 chars).</summary>
    public required string Reasoning { get; init; }

    /// <summary>Confidence score of the decision (0.0 to 1.0).</summary>
    public required float Confidence { get; init; }

    /// <summary>Token usage metrics for the LLM call that produced this decision.</summary>
    public required TokenUsage TokensUsed { get; init; }

    /// <summary>How long it took to process the decision (in milliseconds).</summary>
    public required long ProcessingDurationMs { get; init; }

    /// <summary>True if this decision was served from the Semantic Cache rather than a live LLM call.</summary>
    public bool WasFromCache { get; set; }

    /// <summary>True if the AI failed to make a confident decision and a fallback mechanism was used.</summary>
    public bool FallbackUsed { get; init; }

    /// <summary>When the decision was made (UTC).</summary>
    public DateTime CreatedUtc { get; init; } = DateTime.UtcNow;

    /// <summary>Any extra structured data returned by the agent.</summary>
    public Dictionary<string, object?> AdditionalData { get; init; } = [];
}
