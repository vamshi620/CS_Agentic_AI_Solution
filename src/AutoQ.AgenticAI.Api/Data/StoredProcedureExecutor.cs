using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Polly;

namespace AutoQ.AgenticAI.Api.Data;

public class StoredProcedureExecutor
{
    private readonly ILogger<StoredProcedureExecutor> _logger;
    private readonly int _commandTimeout;
    private readonly ResiliencePipeline _retryPipeline;

    public StoredProcedureExecutor(ILogger<StoredProcedureExecutor> logger, IConfiguration config)
    {
        _logger = logger;
        _commandTimeout = config.GetValue<int>("Sql:CommandTimeoutSeconds", 120);

        _retryPipeline = new ResiliencePipelineBuilder()
            .AddRetry(new Polly.Retry.RetryStrategyOptions
            {
                ShouldHandle = new PredicateBuilder().Handle<SqlException>(ex => ex.Number is -2 or 1205 or 53), // Timeout, Deadlock, Network
                MaxRetryAttempts = 2,
                Delay = TimeSpan.FromSeconds(2),
                BackoffType = DelayBackoffType.Exponential
            })
            .Build();
    }

    public async Task<IReadOnlyList<Dictionary<string, object?>>> ExecuteQuerySpAsync(string connectionString, string spName, object? parameters, CancellationToken ct)
    {
        return await _retryPipeline.ExecuteAsync(async (token) =>
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(token);

            _logger.LogInformation("Executing SP: {SpName}", spName);
            
            // Query dynamic so we get DapperRows back, cast to dict
            var result = await connection.QueryAsync(
                new CommandDefinition(spName, parameters, commandType: CommandType.StoredProcedure, commandTimeout: _commandTimeout, cancellationToken: token));

            return result.Select(r => (Dictionary<string, object?>)((IDictionary<string, object>)r)).ToList();
        }, ct);
    }

    public async Task<int> ExecuteCommandSpAsync(string connectionString, string spName, object? parameters, CancellationToken ct)
    {
        return await _retryPipeline.ExecuteAsync(async (token) =>
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(token);

            _logger.LogInformation("Executing Command SP: {SpName}", spName);
            
            return await connection.ExecuteAsync(
                new CommandDefinition(spName, parameters, commandType: CommandType.StoredProcedure, commandTimeout: _commandTimeout, cancellationToken: token));
        }, ct);
    }
}
