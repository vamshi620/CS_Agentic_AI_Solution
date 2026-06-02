using AutoQ.AgenticAI.Domain.Models;

namespace AutoQ.AgenticAI.Domain.Interfaces;

/// <summary>
/// Service responsible for resolving QNXT database connection information
/// from the centralized Environment API.
/// </summary>
public interface IEnvironmentResolver
{
    /// <summary>
    /// Resolves connection details for a specific database within an environment.
    /// </summary>
    /// <param name="environmentId">The QNXT environment ID.</param>
    /// <param name="databaseName">The logical database name (e.g., PLANDATA, AUTOQ).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The environment database record, or null if not found.</returns>
    Task<EnvironmentDatabase?> ResolveAsync(int environmentId, string databaseName, CancellationToken ct);

    /// <summary>
    /// Retrieves all registered databases for a specific environment.
    /// </summary>
    /// <param name="environmentId">The QNXT environment ID.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A list of all environment databases.</returns>
    Task<IReadOnlyList<EnvironmentDatabase>> ResolveAllAsync(int environmentId, CancellationToken ct);
}
