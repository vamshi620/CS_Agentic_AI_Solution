using AutoQ.AgenticAI.Domain.Models;

namespace AutoQ.AgenticAI.Domain.Interfaces;

/// <summary>
/// Defines the strategy for applying adjudication processing to a claim.
/// </summary>
public interface IProcessingStrategy
{
    /// <summary>The ID of the Custom Solution this strategy applies to.</summary>
    string CustomSolutionId { get; }

    /// <summary>
    /// Processes a single claim and determines the adjudication outcome.
    /// </summary>
    Task<ProcessingResult> ProcessClaimAsync(Claim claim, CustomSolution solution, string connectionString, CancellationToken ct);
}
