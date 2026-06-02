using AutoQ.AgenticAI.Agents.Extensions;
using AutoQ.AgenticAI.Infrastructure.Extensions;
using AutoQ.AgenticAI.Plugins;
using AutoQ.AgenticAI.Worker.Workers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

// Configure infrastructure, plugins, and agents
builder.Services.AddAutoQInfrastructure(builder.Configuration);
builder.Services.AddAutoQPlugins();
builder.Services.AddAutoQAgents(builder.Configuration);

// Register background workers
builder.Services.AddHostedService<ClaimSelectionWorker>();
builder.Services.AddHostedService<ClaimProcessingWorker>();

var host = builder.Build();
host.Run();
