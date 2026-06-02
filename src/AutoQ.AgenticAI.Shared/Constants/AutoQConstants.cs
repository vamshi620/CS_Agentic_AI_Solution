namespace AutoQ.AgenticAI.Shared.Constants;

public static class AutoQConstants
{
    public static class CacheKeys
    {
        public const string EnvDbPrefix = "autoq:env:";
        public const string SemanticPrefix = "autoq:semantic:";
    }

    public static class ServiceBusNames
    {
        public const string ClaimsTopic = "autoq-claims";
        public const string ManualReviewQueue = "autoq-manual-review";
    }

    public static class TelemetryNames
    {
        public const string ActivitySourceName = "AutoQ.AgenticAI";
        public const string MeterName = "AutoQ.AgenticAI";
    }

    public static class DefaultSettings
    {
        public const int MaxTokensPerSession = 50000;
        public const int MaxTokensPerAgent = 10000;
        public const float SemanticCacheSimilarityThreshold = 0.96f;
        public const int BatchSize = 20;
    }

    public static class ModelNames
    {
        public const string Mini = "gpt-4o-mini";
        public const string Full = "gpt-4o";
    }
}
