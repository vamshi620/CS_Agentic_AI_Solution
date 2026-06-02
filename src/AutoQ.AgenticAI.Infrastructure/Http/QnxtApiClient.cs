using System.Net.Http.Json;
using AutoQ.AgenticAI.Domain.Models;

namespace AutoQ.AgenticAI.Infrastructure.Http;

public sealed record ProcessingSpResult(string OutcomeCode, string OutcomeReason, bool Success, string? ErrorMessage);

public interface IQnxtApiClient
{
    Task<IReadOnlyList<Dictionary<string, object?>>> ExecuteSelectionSpAsync(string spName, string connectionString, Dictionary<string, object?> parameters, CancellationToken ct);
    Task<ProcessingSpResult> ExecuteProcessingSpAsync(string spName, string connectionString, string claimId, Dictionary<string, object?> parameters, CancellationToken ct);
    Task<IReadOnlyList<CustomSolution>> GetCustomSolutionsAsync(string connectionString, CancellationToken ct);
}

public sealed class QnxtApiClient(IHttpClientFactory httpClientFactory) : IQnxtApiClient
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient("QnxtApi");

    public async Task<IReadOnlyList<Dictionary<string, object?>>> ExecuteSelectionSpAsync(string spName, string connectionString, Dictionary<string, object?> parameters, CancellationToken ct)
    {
        var req = new { spName, connectionString, parameters };
        var res = await _httpClient.PostAsJsonAsync("/api/selection/execute", req, ct);
        res.EnsureSuccessStatusCode();
        var data = await res.Content.ReadFromJsonAsync<Dictionary<string, object?>>(cancellationToken: ct);
        
        // This is simplified; the actual API might return a specialized wrapper
        return new List<Dictionary<string, object?>>(); 
    }

    public async Task<ProcessingSpResult> ExecuteProcessingSpAsync(string spName, string connectionString, string claimId, Dictionary<string, object?> parameters, CancellationToken ct)
    {
        var req = new { spName, connectionString, claimId, parameters };
        var res = await _httpClient.PostAsJsonAsync("/api/processing/execute", req, ct);
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<ProcessingSpResult>(cancellationToken: ct))!;
    }

    public async Task<IReadOnlyList<CustomSolution>> GetCustomSolutionsAsync(string connectionString, CancellationToken ct)
    {
        _httpClient.DefaultRequestHeaders.Add("x-connection-string", connectionString);
        var res = await _httpClient.GetAsync("/api/selection/solutions", ct);
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<List<CustomSolution>>(cancellationToken: ct))!;
    }
}
