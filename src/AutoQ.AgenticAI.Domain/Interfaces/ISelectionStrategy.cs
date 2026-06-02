using AutoQ.AgenticAI.Domain.Models;

namespace AutoQ.AgenticAI.Domain.Interfaces;

/// <summary>
/// Defines the strategy for selecting claims for a given Custom Solution.
/// </summary>
public interface ISelectionStrategy
{
    /// <summary>The ID of the Custom Solution this strategy applies to.</summary>
    string CustomSolutionId { get; }

    /// <summary>
    /// Selects eligible claims from the database based on the Custom Solution's rules.
    /// </summary>
    Task<IReadOnlyList<Claim>> SelectClaimsAsync(CustomSolution solution, string connectionString, CancellationToken ct);
}
