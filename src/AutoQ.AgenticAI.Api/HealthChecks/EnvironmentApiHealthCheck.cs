using Microsoft.Extensions.Diagnostics.HealthChecks;
using AutoQ.AgenticAI.Infrastructure.Http;

namespace AutoQ.AgenticAI.Api.HealthChecks;

/// <summary>
/// Verifies connectivity to the upstream QNXT Environment API by retrieving a
/// well-known environment ID specified in configuration.
/// </summary>
public sealed class EnvironmentApiHealthCheck(
    EnvironmentApiClient apiClient,
    IConfiguration configuration,
    ILogger<EnvironmentApiHealthCheck> logger) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Use a probe environment ID from config, defaulting to 307
            var envId = configuration.GetValue<int>("EnvironmentApi:ProbeEnvironmentId", 307);

            var response = await apiClient
                .GetEnvironmentDatabasesAsync(envId, ct: cancellationToken)
                .ConfigureAwait(false);

            return response.Results?.Count > 0
                ? HealthCheckResult.Healthy(
                    $"Environment API returned {response.Results.Count} records for envId={envId}.")
                : HealthCheckResult.Degraded(
                    $"Environment API returned 0 records for envId={envId}.");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Environment API health check failed");
            return HealthCheckResult.Unhealthy(
                "Environment API is not reachable.", ex);
        }
    }
}
