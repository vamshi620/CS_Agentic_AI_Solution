namespace AutoQ.AgenticAI.Agents.Configuration;

public class AgentConfiguration
{
    public int MaxIterations { get; set; } = 5;
    public int MaxTokensPerSession { get; set; } = 50000;
    public bool EnableSemanticCache { get; set; } = true;
    public float SemanticCacheThreshold { get; set; } = 0.96f;
    public int BatchSize { get; set; } = 20;
}
