namespace AutoQ.AgenticAI.Infrastructure.AI;

public class TokenBudgetExceededException : Exception
{
    public string SessionId { get; }
    public string AgentName { get; }
    public int CurrentTokens { get; }
    public int BudgetLimit { get; }

    public TokenBudgetExceededException(string sessionId, string agentName, int currentTokens, int budgetLimit)
        : base($"Token budget exceeded for session {sessionId}. Current: {currentTokens}, Limit: {budgetLimit}")
    {
        SessionId = sessionId;
        AgentName = agentName;
        CurrentTokens = currentTokens;
        BudgetLimit = budgetLimit;
    }
}
