using System.Diagnostics.Metrics;
using AutoQ.AgenticAI.Shared.Constants;

namespace AutoQ.AgenticAI.Shared.Telemetry;

public sealed class AutoQMetrics
{
    private readonly Counter<int> _claimsSelectedTotal;
    private readonly Counter<int> _claimsProcessedTotal;
    private readonly Counter<int> _claimsEscalatedTotal;
    private readonly Counter<int> _tokensUsedTotal;
    private readonly Counter<int> _cacheHitsTotal;
    private readonly Histogram<double> _processingDurationMs;
    private readonly Counter<int> _tokenBudgetExceededTotal;

    public AutoQMetrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(AutoQConstants.TelemetryNames.MeterName);

        _claimsSelectedTotal = meter.CreateCounter<int>("claims_selected_total");
        _claimsProcessedTotal = meter.CreateCounter<int>("claims_processed_total");
        _claimsEscalatedTotal = meter.CreateCounter<int>("claims_escalated_total");
        _tokensUsedTotal = meter.CreateCounter<int>("tokens_used_total");
        _cacheHitsTotal = meter.CreateCounter<int>("cache_hits_total");
        _processingDurationMs = meter.CreateHistogram<double>("processing_duration_ms");
        _tokenBudgetExceededTotal = meter.CreateCounter<int>("token_budget_exceeded_total");
    }

    public void RecordClaimSelected(string customSolutionId) => _claimsSelectedTotal.Add(1, new KeyValuePair<string, object?>("custom_solution_id", customSolutionId));
    public void RecordClaimProcessed(string outcomeCode) => _claimsProcessedTotal.Add(1, new KeyValuePair<string, object?>("outcome", outcomeCode));
    public void RecordClaimEscalated() => _claimsEscalatedTotal.Add(1);
    public void RecordTokensUsed(string agentName, string modelTier, int tokens) => _tokensUsedTotal.Add(tokens, new KeyValuePair<string, object?>("agent", agentName), new KeyValuePair<string, object?>("model_tier", modelTier));
    public void RecordCacheHit(string cacheType) => _cacheHitsTotal.Add(1, new KeyValuePair<string, object?>("cache_type", cacheType));
    public void RecordProcessingDuration(double ms) => _processingDurationMs.Record(ms);
    public void RecordTokenBudgetExceeded() => _tokenBudgetExceededTotal.Add(1);
}
