using AutoQ.AgenticAI.Api.Data;
using AutoQ.AgenticAI.Infrastructure.Http;
using Microsoft.AspNetCore.Mvc;

namespace AutoQ.AgenticAI.Api.Endpoints;

public static class ProcessingEndpoints
{
    public static void MapProcessingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/processing");

        group.MapPost("/execute", async ([FromBody] ProcessingRequest req, StoredProcedureExecutor executor, CancellationToken ct) =>
        {
            try
            {
                var rows = await executor.ExecuteCommandSpAsync(req.ConnectionString, req.SpName, req.Parameters, ct);
                
                // If it succeeds, grab the outcome code/reason from parameters if we passed them as OUTPUT params, 
                // but for simplicity here we assume the agent already decided the outcome and we are just applying it.
                var outcomeCode = req.Parameters.TryGetValue("OutcomeCode", out var code) ? code?.ToString() ?? "PROCESSED" : "PROCESSED";
                var outcomeReason = req.Parameters.TryGetValue("OutcomeReason", out var reason) ? reason?.ToString() ?? string.Empty : string.Empty;

                return Results.Ok(new ProcessingSpResult(outcomeCode, outcomeReason, true, null));
            }
            catch (Exception ex)
            {
                return Results.Ok(new ProcessingSpResult("ERROR", "SP Execution Failed", false, ex.Message));
            }
        })
        .WithName("ExecuteProcessing")
        .WithOpenApi();
    }
}

public record ProcessingRequest(string SpName, string ConnectionString, string ClaimId, Dictionary<string, object?> Parameters);
