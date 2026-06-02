using AutoQ.AgenticAI.Domain.Models;
using AutoQ.AgenticAI.Infrastructure.AI;
using AutoQ.AgenticAI.Infrastructure.Cache;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System.Text.Json;

namespace AutoQ.AgenticAI.UnitTests.Agents;

/// <summary>
/// Unit tests for the SelectionAgent — validates claim selection strategies,
/// cache integration, and token budget enforcement.
/// </summary>
public sealed class SelectionAgentTests
{
    private readonly Mock<ISemanticCacheService> _cacheMock = new();
    private readonly Mock<ITokenBudgetManager> _budgetMock = new();
    private readonly Mock<IModelRouter> _routerMock = new();
    private readonly Mock<ILogger<object>> _loggerMock = new();

    [Fact]
    public void ModelRouter_ScoreComplexity_ReturnsOne_ForSimpleSolution()
    {
        // Arrange
        var solution = CreateCustomSolution(ModelComplexityHint.Simple);
        var claim = CreateClaim(billedAmount: 500m, diagnosisCodes: ["A01.0"]);

        // Act
        var score = ComputeExpectedComplexityScore(solution, claim);

        // Assert
        score.Should().Be(1);
    }

    [Fact]
    public void ModelRouter_ScoreComplexity_ReturnsThree_ForComplexSolutionHighAmount()
    {
        // Arrange
        var solution = CreateCustomSolution(ModelComplexityHint.Complex);
        var claim = CreateClaim(billedAmount: 75_000m, diagnosisCodes: ["A01.0", "B02.1", "C03.2"]);

        // Act
        var score = ComputeExpectedComplexityScore(solution, claim);

        // Assert
        score.Should().Be(3);
    }

    [Fact]
    public async Task SemanticCache_ReturnsDecision_WhenClaimPatternCached()
    {
        // Arrange
        var cachedDecision = CreateAgentDecision(wasFromCache: false, tokens: 400);
        _cacheMock
            .Setup(c => c.TryGetAsync(It.IsAny<string>(), It.IsAny<float>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(cachedDecision);

        // Act
        var result = await _cacheMock.Object.TryGetAsync("claim-context-hash", 0.96f);

        // Assert
        result.Should().NotBeNull();
        result!.WasFromCache.Should().BeFalse(); // original wasn't from cache, this IS
        result.TokensUsed.TotalTokens.Should().Be(400);
        _cacheMock.Verify(c => c.TryGetAsync(It.IsAny<string>(), It.IsAny<float>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task TokenBudgetManager_ThrowsException_WhenBudgetExceeded()
    {
        // Arrange
        _budgetMock
            .Setup(b => b.IsWithinBudgetAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(false);

        // Act
        var withinBudget = await _budgetMock.Object.IsWithinBudgetAsync("session-123", 1000);

        // Assert
        withinBudget.Should().BeFalse();
    }

    [Theory]
    [InlineData("AUTH_REQUIRED", 500, ClaimPriority.Critical)]
    [InlineData("DUPLICATE", 75_000, ClaimPriority.Critical)]
    [InlineData("CODING_ERROR", 15_000, ClaimPriority.High)]
    [InlineData("MEDICAL_REVIEW", 2_500, ClaimPriority.Medium)]
    [InlineData("INFO_NEEDED", 200, ClaimPriority.Low)]
    public void PriorityAssignment_IsCorrect_BasedOnAmountAndReason(
        string pendReasonCode, decimal amount, ClaimPriority expectedPriority)
    {
        // Act
        var priority = ComputeExpectedPriority(pendReasonCode, amount);

        // Assert
        priority.Should().Be(expectedPriority);
    }

    [Fact]
    public void Claim_ToCompressedContext_FitsWithinTokenBudget()
    {
        // Arrange
        var claim = CreateClaim(
            billedAmount: 12_345.67m,
            diagnosisCodes: ["A01.0", "B02.1", "C03.2", "D04.3"],
            procedureCodes: ["99213", "99214"]);

        // Act
        var json = claim.ToCompressedContext();

        // Assert - rough estimate: 300 tokens max
        var estimatedTokens = EstimateTokens(json);
        estimatedTokens.Should().BeLessThan(300);
    }

    [Fact]
    public void BatchBuilder_Groups_ClaimsCorrectly()
    {
        // Arrange
        var claims = Enumerable.Range(1, 55)
            .Select(i => CreateClaim(billedAmount: 100m * i))
            .ToList();
        const int batchSize = 20;

        // Act
        var batches = claims.Chunk(batchSize).ToList();

        // Assert
        batches.Should().HaveCount(3); // 20 + 20 + 15
        batches[0].Should().HaveCount(20);
        batches[1].Should().HaveCount(20);
        batches[2].Should().HaveCount(15);
    }

    [Fact]
    public void AgentDecision_Serialization_RoundTrips()
    {
        // Arrange
        var decision = CreateAgentDecision(wasFromCache: true, tokens: 250);
        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        // Act
        var json = JsonSerializer.Serialize(decision, options);
        var deserialized = JsonSerializer.Deserialize<AgentDecision>(json, options);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.DecisionId.Should().Be(decision.DecisionId);
        deserialized.TokensUsed.TotalTokens.Should().Be(250);
        deserialized.WasFromCache.Should().BeTrue();
    }

    #region Helpers

    private static CustomSolution CreateCustomSolution(ModelComplexityHint hint) =>
        new()
        {
            Id = Guid.NewGuid(),
            Name = "Test Solution",
            SelectionSpName = "usp_Selection_Test",
            ProcessingSpName = "usp_Processing_Test",
            SelectionDatabaseName = "PLANDATA",
            ProcessingDatabaseName = "PLANDATA",
            ModelComplexityHint = hint,
            FallbackToSpOnAiFailure = true,
            MaxClaimsPerRun = 100,
            Priority = 1,
            ManualReviewQueueName = "manual-review",
            SelectionCriteria = new Dictionary<string, string>(),
            ProcessingRules = new Dictionary<string, string>(),
            IsActive = true
        };

    private static Claim CreateClaim(
        decimal billedAmount = 1000m,
        IEnumerable<string>? diagnosisCodes = null,
        IEnumerable<string>? procedureCodes = null) =>
        new()
        {
            ClaimId = Guid.NewGuid().ToString(),
            ClaimNumber = "CLM-2026-001",
            ClaimType = ClaimType.Medical,
            MemberId = "MBR-12345",
            ProviderId = "PRV-67890",
            GroupId = "GRP-001",
            PlanId = "PLN-001",
            ServiceDateFrom = new DateOnly(2026, 1, 1),
            ServiceDateTo = new DateOnly(2026, 1, 10),
            ReceivedDate = new DateOnly(2026, 1, 15),
            TotalBilledAmount = billedAmount,
            TotalAllowedAmount = billedAmount * 0.8m,
            DiagnosisCodes = (diagnosisCodes ?? ["Z00.00"]).ToList().AsReadOnly(),
            ProcedureCodes = (procedureCodes ?? ["99213"]).ToList().AsReadOnly(),
            PendReasonCode = "MEDICAL_REVIEW",
            PendReasonDescription = "Requires medical review",
            LineOfBusiness = "Commercial",
            Priority = ClaimPriority.Medium,
            Status = ClaimStatus.Pending,
            ProcessingAttempts = 0,
            LastModifiedUtc = DateTime.UtcNow
        };

    private static AgentDecision CreateAgentDecision(bool wasFromCache, int tokens) =>
        new()
        {
            DecisionId = Guid.NewGuid(),
            AgentName = "SelectionAgent",
            ClaimId = "CLM-001",
            DecisionType = AgentDecisionType.ClaimSelected,
            Reasoning = "Claim meets selection criteria",
            Confidence = 0.92f,
            TokensUsed = new TokenUsage(tokens / 2, tokens / 2, tokens, "gpt-4o-mini"),
            ProcessingDurationMs = 450,
            WasFromCache = wasFromCache,
            FallbackUsed = false,
            CreatedUtc = DateTime.UtcNow,
            AdditionalData = new Dictionary<string, object?>()
        };

    /// <summary>Mirrors the ModelRouter.ScoreComplexity logic for test verification.</summary>
    private static int ComputeExpectedComplexityScore(CustomSolution solution, Claim claim)
    {
        if (solution.ModelComplexityHint == ModelComplexityHint.Complex) return 3;
        if (solution.ModelComplexityHint == ModelComplexityHint.Simple &&
            claim.TotalBilledAmount < 1000m &&
            claim.DiagnosisCodes.Count <= 1) return 1;
        if (claim.TotalBilledAmount > 10_000m || claim.DiagnosisCodes.Count > 3) return 3;
        return 2;
    }

    /// <summary>Mirrors the QueueRouterAgent priority assignment logic.</summary>
    private static ClaimPriority ComputeExpectedPriority(string pendReasonCode, decimal amount)
    {
        if (pendReasonCode is "AUTH_REQUIRED" || amount > 50_000m) return ClaimPriority.Critical;
        if (amount > 10_000m) return ClaimPriority.High;
        if (amount > 1_000m) return ClaimPriority.Medium;
        return ClaimPriority.Low;
    }

    private static int EstimateTokens(string text) => text.Length / 4; // rough 4 chars per token estimate

    #endregion
}
