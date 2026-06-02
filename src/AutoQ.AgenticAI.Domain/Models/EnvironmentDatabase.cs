using System.Text.Json.Serialization;

namespace AutoQ.AgenticAI.Domain.Models;

/// <summary>
/// Represents a single database entry returned by the QNXT Environment API.
/// Each environment (identified by envId) has multiple named databases.
/// </summary>
public sealed record EnvironmentDatabase(
    [property: JsonPropertyName("envId")]          int    EnvId,
    [property: JsonPropertyName("name")]           string Name,
    [property: JsonPropertyName("server")]         string Server,
    [property: JsonPropertyName("databaseName")]   string DatabaseName,
    [property: JsonPropertyName("schemeVersionMajor")] int SchemeVersionMajor,
    [property: JsonPropertyName("schemeVersionMinor")] int SchemeVersionMinor,
    [property: JsonPropertyName("dbPlatformType")] int    DbPlatformType,
    [property: JsonPropertyName("entityState")]    int    EntityState);

/// <summary>Process metadata returned alongside the environment API results.</summary>
public sealed record ProcessMetadata(
    [property: JsonPropertyName("conversationId")]  string? ConversationId,
    [property: JsonPropertyName("transactionId")]   string? TransactionId);

/// <summary>
/// The full response payload from the QNXT Environment API.
/// Contains all databases configured for a given environment ID.
/// </summary>
public sealed record EnvironmentApiResponse(
    [property: JsonPropertyName("results")]         List<EnvironmentDatabase> Results,
    [property: JsonPropertyName("processMetadata")] ProcessMetadata?          ProcessMetadata);

/// <summary>
/// Well-known database name constants returned by the QNXT Environment API.
/// Use these constants when resolving specific databases for a given environment.
/// </summary>
public static class DatabaseNameConstants
{
    /// <summary>AutoQ custom solution database.</summary>
    public const string AutoQ            = "AUTOQ";

    /// <summary>ERS message store database.</summary>
    public const string ErsMessageStore  = "ERS_MESSAGESTORE";

    /// <summary>Plan audit database.</summary>
    public const string PlanAudit        = "PLANAUDIT";

    /// <summary>Primary QNXT plan data database — main claims and member data.</summary>
    public const string PlanData         = "PLANDATA";

    /// <summary>Plan event database.</summary>
    public const string PlanEvent        = "PLANEVENT";

    /// <summary>Plan integration database.</summary>
    public const string PlanIntegration  = "PLANINTEGRATION";

    /// <summary>Plan report database (shares physical DB with PlanData in many environments).</summary>
    public const string PlanReport       = "PLANREPORT";

    /// <summary>QNXT enterprise / QCSI database.</summary>
    public const string QEnterprise      = "QENTERPRISE";

    /// <summary>Reporting database.</summary>
    public const string ReportDb         = "REPORTDB";
}
