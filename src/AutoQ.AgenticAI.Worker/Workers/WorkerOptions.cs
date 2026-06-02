namespace AutoQ.AgenticAI.Worker.Workers;

/// <summary>
/// Strongly-typed options for Worker Service configuration.
/// Bound from the "Worker" section of appsettings.json.
/// </summary>
public sealed class WorkerOptions
{
    /// <summary>QNXT environment ID to process claims for.</summary>
    public int EnvironmentId { get; init; } = 307;

    /// <summary>How often the selection worker runs, in minutes.</summary>
    public int SelectionIntervalMinutes { get; init; } = 120;

    /// <summary>Maximum concurrent Service Bus message processing tasks.</summary>
    public int MaxConcurrentProcessing { get; init; } = 5;

    /// <summary>Service Bus prefetch count for throughput optimization.</summary>
    public int PrefetchCount { get; init; } = 10;
}
