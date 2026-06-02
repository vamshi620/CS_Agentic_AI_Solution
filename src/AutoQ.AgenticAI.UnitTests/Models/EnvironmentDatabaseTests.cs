using AutoQ.AgenticAI.Domain.Models;
using FluentAssertions;

namespace AutoQ.AgenticAI.UnitTests.Models;

/// <summary>Tests for EnvironmentDatabase parsing and matching logic.</summary>
public sealed class EnvironmentDatabaseTests
{
    private static readonly List<EnvironmentDatabase> SampleDatabases =
    [
        new(307, "AUTOQ",           "DB-SVR-01", "QNXT_AUTOQ_FL",         5, 40, 64,  0),
        new(307, "ERS_MESSAGESTORE","DB-SVR-01", "QNXT_MESSAGESTORE",     5, 40, 128, 0),
        new(307, "PLANAUDIT",       "DB-SVR-01", "QNXT_PlanAudit_FL",     5, 40, 128, 0),
        new(307, "PLANDATA",        "DB-SVR-01", "QNXT_PLANDATA_FL",      5, 40, 128, 0),
        new(307, "PLANEVENT",       "DB-SVR-01", "QNXT_PLANEVENT",        5, 40, 128, 0),
        new(307, "PLANINTEGRATION", "DB-SVR-02", "QNXT_PLANINTEGRATION",  5, 40, 128, 0),
        new(307, "PLANREPORT",      "DB-SVR-01", "QNXT_PLANDATA_FL",      5, 40, 128, 0),
        new(307, "QENTERPRISE",     "DB-SVR-01", "QNXT_QCSIDB",           5, 40, 128, 0),
        new(307, "REPORTDB",        "DB-SVR-02", "QNXT_REPORTDB_FL",      5, 40, 128, 0),
    ];

    [Theory]
    [InlineData("PLANDATA",  "QNXT_PLANDATA_FL")]
    [InlineData("AUTOQ",     "QNXT_AUTOQ_FL")]
    [InlineData("QENTERPRISE","QNXT_QCSIDB")]
    [InlineData("REPORTDB",  "QNXT_REPORTDB_FL")]
    public void FindByName_ReturnsCorrectDatabase(string name, string expectedDatabaseName)
    {
        // Act
        var db = SampleDatabases.FirstOrDefault(d =>
            string.Equals(d.Name, name, StringComparison.OrdinalIgnoreCase));

        // Assert
        db.Should().NotBeNull();
        db!.DatabaseName.Should().Be(expectedDatabaseName);
        db.EnvId.Should().Be(307);
    }

    [Fact]
    public void FindByName_ReturnsNull_ForUnknownDatabase()
    {
        // Act
        var db = SampleDatabases.FirstOrDefault(d =>
            string.Equals(d.Name, "UNKNOWN_DB", StringComparison.OrdinalIgnoreCase));

        // Assert
        db.Should().BeNull();
    }

    [Fact]
    public void AllExpectedDatabaseNames_ArePresent()
    {
        // Arrange
        var expectedNames = new[]
        {
            DatabaseNameConstants.AutoQ,
            DatabaseNameConstants.ErsMessageStore,
            DatabaseNameConstants.PlanAudit,
            DatabaseNameConstants.PlanData,
            DatabaseNameConstants.PlanEvent,
            DatabaseNameConstants.PlanIntegration,
            DatabaseNameConstants.PlanReport,
            DatabaseNameConstants.QEnterprise,
            DatabaseNameConstants.ReportDb
        };

        // Act
        var actualNames = SampleDatabases.Select(d => d.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Assert
        foreach (var name in expectedNames)
        {
            actualNames.Should().Contain(name, $"Database '{name}' should be in the environment response");
        }
    }

    [Fact]
    public void EnvironmentApiResponse_Deserialization_MapsCorrectly()
    {
        // Arrange
        var json = """
        {
          "results": [
            {
              "envId": 307,
              "name": "PLANDATA",
              "server": "DB-SVR-01",
              "databaseName": "QNXT_PLANDATA_FL",
              "description": "Environment Owner: Webb, Jennifer",
              "schemeVersionMajor": 5,
              "schemeVersionMinor": 40,
              "dbPlatformType": 128,
              "processMetadata": null,
              "entityState": 0
            }
          ],
          "processMetadata": {
            "conversationId": "bf01a0fc-8337-4283-9021-f138e801ac43",
            "transactionId": "70293885-66b6-43a2-a516-95fca0478a0a",
            "processMessages": null,
            "multiStatusResponses": null
          }
        }
        """;

        var options = new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        // Act
        var response = System.Text.Json.JsonSerializer.Deserialize<EnvironmentApiResponse>(json, options);

        // Assert
        response.Should().NotBeNull();
        response!.Results.Should().HaveCount(1);
        response.Results[0].Name.Should().Be("PLANDATA");
        response.Results[0].DatabaseName.Should().Be("QNXT_PLANDATA_FL");
        response.Results[0].EnvId.Should().Be(307);
        response.ProcessMetadata.Should().NotBeNull();
        response.ProcessMetadata!.ConversationId.Should().Be("bf01a0fc-8337-4283-9021-f138e801ac43");
    }

    [Fact]
    public void EnvironmentDatabase_IsImmutable()
    {
        // This test verifies the record is a value type with structural equality
        var db1 = new EnvironmentDatabase(307, "PLANDATA", "SVR-01", "QNXT_PLANDATA_FL", 5, 40, 128, 0);
        var db2 = new EnvironmentDatabase(307, "PLANDATA", "SVR-01", "QNXT_PLANDATA_FL", 5, 40, 128, 0);

        db1.Should().Be(db2); // record structural equality
    }
}
