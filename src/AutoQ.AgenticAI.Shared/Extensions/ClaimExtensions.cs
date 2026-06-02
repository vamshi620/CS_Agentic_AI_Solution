using System.Text.Json;
using AutoQ.AgenticAI.Domain.Models;

namespace AutoQ.AgenticAI.Shared.Extensions;

public static class ClaimExtensions
{
    /// <summary>
    /// Returns a compact JSON string representing the claim suitable for an LLM prompt.
    /// Excludes PII and unnecessary fields to save tokens.
    /// </summary>
    public static string ToCompressedContext(this Claim claim)
    {
        var context = new
        {
            Type = claim.ClaimType.ToString(),
            Billed = claim.TotalBilledAmount,
            Dx = claim.DiagnosisCodes,
            Px = claim.ProcedureCodes,
            Reason = claim.PendReasonCode,
            Priority = claim.Priority.ToString()
        };
        return JsonSerializer.Serialize(context, new JsonSerializerOptions { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull });
    }

    /// <summary>
    /// Estimates the token count of the compressed context (rough approximation: length / 4).
    /// </summary>
    public static int EstimateTokenCount(this Claim claim)
    {
        return claim.ToCompressedContext().Length / 4;
    }

    /// <summary>
    /// Computes a baseline complexity score (1-3) based solely on claim attributes.
    /// </summary>
    public static int GetComplexityScore(this Claim claim)
    {
        if (claim.TotalBilledAmount > 10_000m || claim.DiagnosisCodes.Count > 3) return 3;
        if (claim.TotalBilledAmount < 1_000m && claim.DiagnosisCodes.Count <= 1) return 1;
        return 2;
    }
}
