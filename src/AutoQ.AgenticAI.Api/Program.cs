using AutoQ.AgenticAI.Api.Data;
using AutoQ.AgenticAI.Api.Endpoints;
using AutoQ.AgenticAI.Api.Middleware;
using AutoQ.AgenticAI.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "AutoQ Agentic AI API", Version = "v1" });
});

// Configure Infrastructure (Cache, HTTP clients, Resiliency, etc.)
builder.Services.AddAutoQInfrastructure(builder.Configuration);

// Add API-specific data access
builder.Services.AddSingleton<StoredProcedureExecutor>();
builder.Services.AddSingleton<CustomSolutionRepository>();

// Add basic Health Checks
builder.Services.AddHealthChecks();

// (Optional) Add OpenTelemetry if configured
// builder.Services.AddOpenTelemetry().WithTracing(...).WithMetrics(...)

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler("/error");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<RequestCorrelationMiddleware>();

// Map Endpoints
app.MapEnvironmentEndpoints();
app.MapSelectionEndpoints();
app.MapProcessingEndpoints();
app.MapHealthEndpoints();

app.MapGet("/error", () => Results.Problem("An unexpected error occurred."));

app.Run();
