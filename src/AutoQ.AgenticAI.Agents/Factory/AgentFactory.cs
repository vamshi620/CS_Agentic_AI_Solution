using AutoQ.AgenticAI.Agents.Configuration;
using AutoQ.AgenticAI.Agents.Processing;
using AutoQ.AgenticAI.Agents.Selection;
using AutoQ.AgenticAI.Domain.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;

namespace AutoQ.AgenticAI.Agents.Factory;

public sealed class AgentFactory(
    IServiceProvider serviceProvider,
    IOptions<AgentConfiguration> config,
    ILogger<AgentFactory> logger)
{
    public Kernel CreateKernelForSolution(CustomSolution solution)
    {
        return serviceProvider.GetRequiredService<Kernel>();
    }

    public SelectionAgent CreateSelectionAgent(CustomSolution solution)
    {
        return serviceProvider.GetRequiredService<SelectionAgent>();
    }

    public ProcessingAgent CreateProcessingAgent(CustomSolution solution)
    {
        return serviceProvider.GetRequiredService<ProcessingAgent>();
    }
}
