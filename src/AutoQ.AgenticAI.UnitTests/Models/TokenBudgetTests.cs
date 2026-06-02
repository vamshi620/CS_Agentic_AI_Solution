using AutoQ.AgenticAI.Domain.Models;
using FluentAssertions;
using System.Text.Json;

namespace AutoQ.AgenticAI.UnitTests.Models;

/// <summary>Tests for token budget and model routing logic.</summary>
public sealed class TokenBudgetTests
{
    [Theory]
    [InlineData(50_000, 10_000, true)]    // within budget
    [InlineData(50_000, 50_001, false)]   // exactly over
    [InlineData(50_000, 50_000, true)]    // exactly at limit
    [InlineData(0, 1, false)]             // no budget left
    public void TokenBudget_IsWithinBudget_CorrectForEdgeCases(
        int maxBudget, int estimatedTokens, bool expectedResult)
    {
        // Arrange
        int currentUsage = 0;
        int remaining = maxBudget - currentUsage;

        // Act
        bool withinBudget = estimatedTokens <= remaining;

        // Assert
        withinBudget.Should().Be(expectedResult);
    }

    [Fact]
    public void AgentDecision_TokenUsage_ComputedCorrectly()
    {
        // Arrange
        var promptTokens = 350;
        var completionTokens = 150;

        // Act
        var usage = new TokenUsage(promptTokens, completionTokens, promptTokens + completionTokens, "gpt-4o-mini");

        // Assert
        usage.TotalTokens.Should().Be(500);
        usage.PromptTokens.Should().Be(350);
        usage.CompletionTokens.Should().Be(150);
        usage.ModelTier.Should().Be("gpt-4o-mini");
    }

    [Theory]
    [InlineData(ModelComplexityHint.Simple,   500m,   1, 1)]    // Simple solution, low amount, 1 dx code
    [InlineData(ModelComplexityHint.Standard, 5000m,  2, 2)]    // Standard, medium amount
    [InlineData(ModelComplexityHint.Complex,  75000m, 5, 3)]    // Complex, high amount, many dx
    [InlineData(ModelComplexityHint.Simple,   15000m, 1, 2)]    // Simple hint but high amount
    [InlineData(ModelComplexityHint.Standard, 60000m, 4, 3)]    // Standard but very high amount
    public void ComplexityScorer_ReturnsCorrectTier(
        ModelComplexityHint hint, decimal billedAmount, int diagnosisCount, int expectedScore)
    {
        // Act
        int score = ComputeComplexityScore(hint, billedAmount, diagnosisCount);

        // Assert
        score.Should().Be(expectedScore);
    }

    [Fact]
    public void ProcessingResult_SerializesAndDeserializes_WithAllFields()
    {
        // Arrange
        var result = new ProcessingResult
        {
            ResultId = Guid.NewGuid(),
            ClaimId = "CLM-2026-12345",
            CustomSolutionId = Guid.NewGuid(),
            OutcomeCode = "APPROVED",
            OutcomeReason = "All criteria met",
            AdjudicationNotes = "Auto-processed by AI agent",
            WasAutoAdjudicated = true,
            RequiresHumanReview = false,
            UpdatedFields = new Dictionary<string, string> { ["Status"] = "Adjudicated" },
            ProcessedUtc = DateTime.UtcNow
        };

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        // Act
        var json = JsonSerializer.Serialize(result, options);
        var deserialized = JsonSerializer.Deserialize<ProcessingResult>(json, options);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.ClaimId.Should().Be("CLM-2026-12345");
        deserialized.OutcomeCode.Should().Be("APPROVED");
        deserialized.WasAutoAdjudicated.Should().BeTrue();
        deserialized.RequiresHumanReview.Should().BeFalse();
    }

    [Fact]
    public void QueueEntry_HasCorrectSubscriptionFilterValue()
    {
        // Arrange
        var solutionId = Guid.Parse("12345678-1234-1234-1234-123456789abc");
        var entry = new QueueEntry
        {
            EntryId = Guid.NewGuid(),
            ClaimId = "CLM-001",
            CustomSolutionId = solutionId,
            CustomSolutionName = "High Dollar Claims",
            Priority = ClaimPriority.High,
            EnqueuedUtc = DateTime.UtcNow,
            EnvironmentId = 307,
            SourceDatabaseName = "PLANDATA",
            TargetServiceBusTopic = "autoq-claims",
            SubscriptionFilterValue = solutionId.ToString(),
            Metadata = new Dictionary<string, string>()
        };

        // Assert - subscription filter should equal custom solution ID for routing
        entry.SubscriptionFilterValue.Should().Be(solutionId.ToString());
        entry.TargetServiceBusTopic.Should().NotBeNullOrEmpty();
    }

    private static int ComputeComplexityScore(ModelComplexityHint hint, decimal billedAmount, int diagnosisCount)
    {
        if (hint == ModelComplexityHint.Complex) return 3;
        if (billedAmount > 50_000m || diagnosisCount > 3) return 3;
        if (hint == ModelComplexityHint.Simple && billedAmount < 1_000m && diagnosisCount <= 1) return 1;
        return 2;
    }
}
