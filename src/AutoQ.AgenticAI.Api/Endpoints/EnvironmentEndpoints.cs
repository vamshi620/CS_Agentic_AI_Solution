using AutoQ.AgenticAI.Domain.Interfaces;

namespace AutoQ.AgenticAI.Api.Endpoints;

public static class EnvironmentEndpoints
{
    public static void MapEnvironmentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/environment");

        group.MapGet("/{environmentId:int}/databases", async (int environmentId, IEnvironmentResolver resolver, CancellationToken ct) =>
        {
            var databases = await resolver.ResolveAllAsync(environmentId, ct);
            return Results.Ok(databases);
        })
        .WithName("GetEnvironmentDatabases")
        .WithOpenApi();

        group.MapGet("/{environmentId:int}/database/{databaseName}", async (int environmentId, string databaseName, IEnvironmentResolver resolver, CancellationToken ct) =>
        {
            var db = await resolver.ResolveAsync(environmentId, databaseName, ct);
            return db is not null ? Results.Ok(db) : Results.NotFound();
        })
        .WithName("GetEnvironmentDatabase")
        .WithOpenApi();
    }
}
