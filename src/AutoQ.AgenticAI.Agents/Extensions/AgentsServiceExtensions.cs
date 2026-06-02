using AutoQ.AgenticAI.Agents.Audit;
using AutoQ.AgenticAI.Agents.Configuration;
using AutoQ.AgenticAI.Agents.Factory;
using AutoQ.AgenticAI.Agents.Filters;
using AutoQ.AgenticAI.Agents.Orchestrator;
using AutoQ.AgenticAI.Agents.Processing;
using AutoQ.AgenticAI.Agents.QueueRouter;
using AutoQ.AgenticAI.Agents.Selection;
using AutoQ.AgenticAI.Plugins;
using AutoQ.AgenticAI.Shared.Telemetry;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;

namespace AutoQ.AgenticAI.Agents.Extensions;

public static class AgentsServiceExtensions
{
    public static IServiceCollection AddAutoQAgents(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<AgentConfiguration>(config.GetSection("AgentOptions"));

        services.AddSingleton<AgentFactory>();
        services.AddSingleton<AutoQMetrics>();

        services.AddTransient<OrchestratorAgent>();
        services.AddTransient<SelectionAgent>();
        services.AddTransient<ProcessingAgent>();
        services.AddTransient<QueueRouterAgent>();
        services.AddTransient<AuditAgent>();

        // Register default Kernel (can be overridden by Factory)
        services.AddTransient<Kernel>(sp =>
        {
            var builder = Kernel.CreateBuilder();
            // In a real app, add AzureOpenAI service here
            
            // Add plugins
            // Plugins will be injected directly into the agents or resolved as needed
            builder.Services.AddSingleton<IPromptRenderFilter, TokenTrackingFilter>();
            builder.Services.AddSingleton<IFunctionInvocationFilter, TokenTrackingFilter>();
            return builder.Build();
        });

        return services;
    }
}
