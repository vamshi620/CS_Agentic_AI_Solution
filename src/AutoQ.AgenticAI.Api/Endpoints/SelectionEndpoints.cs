using AutoQ.AgenticAI.Api.Data;
using Microsoft.AspNetCore.Mvc;

namespace AutoQ.AgenticAI.Api.Endpoints;

public static class SelectionEndpoints
{
    public static void MapSelectionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/selection");

        group.MapPost("/execute", async ([FromBody] SelectionRequest req, StoredProcedureExecutor executor, CancellationToken ct) =>
        {
            var results = await executor.ExecuteQuerySpAsync(req.ConnectionString, req.SpName, req.Parameters, ct);
            return Results.Ok(new { claims = results, totalCount = results.Count });
        })
        .WithName("ExecuteSelection")
        .WithOpenApi();

        group.MapGet("/solutions", async ([FromHeader(Name = "x-connection-string")] string connectionString, CustomSolutionRepository repo, CancellationToken ct) =>
        {
            var solutions = await repo.GetAllActiveAsync(connectionString, ct);
            return Results.Ok(solutions);
        })
        .WithName("GetCustomSolutions")
        .WithOpenApi();
    }
}

public record SelectionRequest(string SpName, string ConnectionString, Dictionary<string, object?> Parameters);
