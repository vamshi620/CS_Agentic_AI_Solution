using System.Text.Json;
using AutoQ.AgenticAI.Agents.Processing;
using AutoQ.AgenticAI.Domain.Models;
using AutoQ.AgenticAI.Shared.Constants;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AutoQ.AgenticAI.Worker.Workers;

public sealed class ClaimProcessingWorker(
    ProcessingAgent processingAgent,
    ServiceBusClient serviceBusClient,
    IConfiguration config,
    ILogger<ClaimProcessingWorker> logger) : BackgroundService
{
    private ServiceBusProcessor? _processor;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Claim Processing Worker starting.");

        var topicName = config.GetValue<string>("ServiceBus:ClaimsTopic") ?? AutoQConstants.ServiceBusNames.ClaimsTopic;
        var subscriptionName = config.GetValue<string>("ServiceBus:SubscriptionName") ?? "AutoQProcessor";

        _processor = serviceBusClient.CreateProcessor(topicName, subscriptionName, new ServiceBusProcessorOptions
        {
            MaxConcurrentCalls = 10,
            AutoCompleteMessages = false
        });

        _processor.ProcessMessageAsync += MessageHandler;
        _processor.ProcessErrorAsync += ErrorHandler;

        await _processor.StartProcessingAsync(stoppingToken);

        // Wait until cancellation
        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Claim Processing Worker stopping.");
        }
        finally
        {
            await _processor.StopProcessingAsync(CancellationToken.None);
            await _processor.DisposeAsync();
        }
    }

    private async Task MessageHandler(ProcessMessageEventArgs args)
    {
        var sessionId = Guid.NewGuid().ToString();
        try
        {
            var body = args.Message.Body.ToString();
            var entry = JsonSerializer.Deserialize<QueueEntry>(body);

            if (entry is null)
            {
                logger.LogWarning("Failed to deserialize QueueEntry from message {MessageId}", args.Message.MessageId);
                await args.DeadLetterMessageAsync(args.Message, "InvalidPayload", "Could not deserialize payload.");
                return;
            }

            // In a real scenario, we'd look up the CustomSolution and EnvironmentDatabase here
            var dummySolution = new CustomSolution { 
                Id = entry.CustomSolutionId, 
                Name = "Simulated", 
                SelectionSpName = "N/A", 
                ProcessingSpName = "N/A",
                SelectionDatabaseName = "PLANDATA",
                ProcessingDatabaseName = "PLANDATA"
            };
            
            var dummyDb = new EnvironmentDatabase(entry.EnvironmentId, "PLANDATA", "SERVER", "QNXT_DB", 5, 40, 128, 0);

            var result = await processingAgent.ProcessClaimAsync(entry, dummySolution, dummyDb, sessionId, args.CancellationToken);

            logger.LogInformation("Processed claim {ClaimId}. Outcome: {OutcomeCode}", result.ClaimId, result.OutcomeCode);

            await args.CompleteMessageAsync(args.Message, args.CancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error processing message {MessageId}", args.Message.MessageId);
            
            // Basic retry/abandon logic
            if (args.Message.DeliveryCount > 3)
            {
                await args.DeadLetterMessageAsync(args.Message, "MaxRetriesExceeded", ex.Message);
            }
            else
            {
                await args.AbandonMessageAsync(args.Message);
            }
        }
    }

    private Task ErrorHandler(ProcessErrorEventArgs args)
    {
        logger.LogError(args.Exception, "Service Bus processor error on {EntityPath}", args.EntityPath);
        return Task.CompletedTask;
    }
}
