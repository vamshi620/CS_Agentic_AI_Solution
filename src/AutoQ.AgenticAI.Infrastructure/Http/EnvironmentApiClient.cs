using System.Net.Http.Json;
using System.Text.Json;
using AutoQ.AgenticAI.Domain.Models;
using Microsoft.Extensions.Logging;

namespace AutoQ.AgenticAI.Infrastructure.Http;

public sealed class EnvironmentApiClient(
    IHttpClientFactory httpClientFactory,
    ILogger<EnvironmentApiClient> logger)
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient("EnvironmentApi");
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task<EnvironmentApiResponse> GetEnvironmentDatabasesAsync(int environmentId, CancellationToken ct)
    {
        var url = $"/api/environments/{environmentId}/databases";
        logger.LogInformation("Fetching databases for environment {EnvironmentId}", environmentId);

        var response = await _httpClient.GetAsync(url, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<EnvironmentApiResponse>(_jsonOptions, ct);
        
        if (result is null)
        {
            throw new InvalidOperationException($"Failed to deserialize environment API response for env {environmentId}");
        }

        return result;
    }
}
