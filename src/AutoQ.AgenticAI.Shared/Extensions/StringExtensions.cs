using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace AutoQ.AgenticAI.Shared.Extensions;

public static partial class StringExtensions
{
    /// <summary>
    /// Generates a SHA-256 hash for semantic cache keys.
    /// </summary>
    public static string HashForCacheKey(this string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    /// <summary>
    /// Truncates string for AI prompt to fit token limits roughly (4 chars ~ 1 token).
    /// </summary>
    public static string TruncateForAI(this string input, int maxTokenEstimate)
    {
        if (string.IsNullOrEmpty(input)) return input;
        int maxChars = maxTokenEstimate * 4;
        return input.Length <= maxChars ? input : input[..maxChars] + "...";
    }

    /// <summary>
    /// Strips likely PII (simple regex demo) before logging.
    /// </summary>
    public static string SanitizeForLogging(this string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        // Basic example: hide SSNs or specific ID formats
        return SsnRegex().Replace(input, "***-**-****");
    }

    [GeneratedRegex(@"\b\d{3}-\d{2}-\d{4}\b")]
    private static partial Regex SsnRegex();
}
