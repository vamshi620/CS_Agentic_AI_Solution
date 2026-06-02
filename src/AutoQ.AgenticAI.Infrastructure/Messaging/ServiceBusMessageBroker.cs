using System.Text.Json;
using AutoQ.AgenticAI.Domain.Models;
using AutoQ.AgenticAI.Shared.Constants;
using Azure.Messaging.ServiceBus;

namespace AutoQ.AgenticAI.Infrastructure.Messaging;

public interface IMessageBroker
{
    Task EnqueueClaimAsync(QueueEntry entry, CancellationToken ct);
    Task EnqueueBatchAsync(IEnumerable<QueueEntry> entries, CancellationToken ct);
    Task EnqueueToManualReviewAsync(string claimId, string customSolutionId, string reason, CancellationToken ct);
}

public sealed class ServiceBusMessageBroker(ServiceBusClient client) : IMessageBroker
{
    private readonly ServiceBusSender _claimsSender = client.CreateSender(AutoQConstants.ServiceBusNames.ClaimsTopic);
    private readonly ServiceBusSender _manualReviewSender = client.CreateSender(AutoQConstants.ServiceBusNames.ManualReviewQueue);

    public async Task EnqueueClaimAsync(QueueEntry entry, CancellationToken ct)
    {
        var msg = CreateMessage(entry);
        await _claimsSender.SendMessageAsync(msg, ct);
    }

    public async Task EnqueueBatchAsync(IEnumerable<QueueEntry> entries, CancellationToken ct)
    {
        using var batch = await _claimsSender.CreateMessageBatchAsync(ct);
        foreach (var entry in entries)
        {
            var msg = CreateMessage(entry);
            if (!batch.TryAddMessage(msg))
            {
                // Send current batch and create new one if full
                await _claimsSender.SendMessagesAsync(batch, ct);
                batch.Dispose();
                var newBatch = await _claimsSender.CreateMessageBatchAsync(ct);
                newBatch.TryAddMessage(msg);
            }
        }
        await _claimsSender.SendMessagesAsync(batch, ct);
    }

    public async Task EnqueueToManualReviewAsync(string claimId, string customSolutionId, string reason, CancellationToken ct)
    {
        var msg = new ServiceBusMessage(JsonSerializer.Serialize(new { claimId, customSolutionId, reason }))
        {
            ApplicationProperties =
            {
                { "CustomSolutionId", customSolutionId },
                { "IsEscalation", true }
            }
        };
        await _manualReviewSender.SendMessageAsync(msg, ct);
    }

    private static ServiceBusMessage CreateMessage(QueueEntry entry)
    {
        var json = JsonSerializer.Serialize(entry);
        return new ServiceBusMessage(json)
        {
            ApplicationProperties =
            {
                { "CustomSolutionId", entry.CustomSolutionId.ToString() },
                { "Priority", (int)entry.Priority },
                { "EnvironmentId", entry.EnvironmentId }
            }
        };
    }
}
