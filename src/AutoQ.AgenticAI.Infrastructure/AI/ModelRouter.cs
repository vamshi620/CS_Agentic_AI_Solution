using AutoQ.AgenticAI.Domain.Models;
using Microsoft.Extensions.Configuration;

namespace AutoQ.AgenticAI.Infrastructure.AI;

public interface IModelRouter
{
    (string ModelName, string EndpointKey) GetChatClientAsync(int complexityScore, CancellationToken ct);
    int ScoreComplexity(CustomSolution solution, Claim? claim);
}

public sealed class ModelRouter(IConfiguration config) : IModelRouter
{
    private readonly string _miniModel = config.GetValue<string>("AI:AzureOpenAI:MiniModelDeployment") ?? "gpt-4o-mini";
    private readonly string _fullModel = config.GetValue<string>("AI:AzureOpenAI:FullModelDeployment") ?? "gpt-4o";

    public (string ModelName, string EndpointKey) GetChatClientAsync(int complexityScore, CancellationToken ct)
    {
        // Simple routing strategy based on tier
        if (complexityScore >= 3)
        {
            return (_fullModel, "AzureOpenAI");
        }
        return (_miniModel, "AzureOpenAI");
    }

    public int ScoreComplexity(CustomSolution solution, Claim? claim)
    {
        if (solution.ModelComplexityHint == ModelComplexityHint.Complex) return 3;
        
        if (claim is not null)
        {
            if (claim.TotalBilledAmount > 10_000m || claim.DiagnosisCodes.Count > 3) return 3;
            if (solution.ModelComplexityHint == ModelComplexityHint.Simple &&
                claim.TotalBilledAmount < 1000m &&
                claim.DiagnosisCodes.Count <= 1) return 1;
        }

        return 2;
    }
}
