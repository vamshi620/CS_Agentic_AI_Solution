using System.Data;
using AutoQ.AgenticAI.Domain.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace AutoQ.AgenticAI.Api.Data;

public class CustomSolutionRepository(ILogger<CustomSolutionRepository> logger)
{
    public async Task<IReadOnlyList<CustomSolution>> GetAllActiveAsync(string connectionString, CancellationToken ct)
    {
        logger.LogInformation("Fetching all active custom solutions");
        
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(ct);

        const string sql = """
            SELECT cs.Id, cs.Name, cs.Description, cs.IsActive, cs.SelectionSpName, cs.ProcessingSpName, 
                   cs.SelectionDatabaseName, cs.ProcessingDatabaseName, cs.MaxClaimsPerRun, cs.Priority, 
                   cs.ModelComplexityHint, cs.FallbackToSpOnAiFailure, cs.ManualReviewQueueName,
                   c.CriteriaKey, c.CriteriaValue, c.CriteriaType
            FROM tbl_CustomSolution cs
            LEFT JOIN tbl_CustomSolutionCriteria c ON cs.Id = c.SolutionId
            WHERE cs.IsActive = 1
        """;

        var solutionDict = new Dictionary<Guid, CustomSolution>();

        await connection.QueryAsync<CustomSolution, dynamic, CustomSolution>(
            new CommandDefinition(sql, cancellationToken: ct),
            (cs, c) =>
            {
                if (!solutionDict.TryGetValue(cs.Id, out var currentCs))
                {
                    currentCs = cs;
                    solutionDict.Add(currentCs.Id, currentCs);
                }

                if (c != null)
                {
                    string key = c.CriteriaKey;
                    string val = c.CriteriaValue;
                    string type = c.CriteriaType; // 'Selection' or 'Processing'

                    if (type == "Selection")
                        currentCs.SelectionCriteria[key] = val;
                    else if (type == "Processing")
                        currentCs.ProcessingRules[key] = val;
                }

                return currentCs;
            },
            splitOn: "CriteriaKey"
        );

        return solutionDict.Values.OrderBy(s => s.Priority).ToList();
    }
}
