using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.Extensions.Logging;
using ServiceBooking.Application.Common.Interfaces;
using ServiceBooking.Application.Common.Models;
using System.Diagnostics;
using System.Text.Json;

namespace ServiceBooking.Infrastructure.Messaging;

public class AzureServiceBusMessageBus : IMessageBus
{
    private readonly ServiceBusClient _client;
    private readonly ILogger<AzureServiceBusMessageBus> _logger;

    public AzureServiceBusMessageBus(ServiceBusClient client, ILogger<AzureServiceBusMessageBus> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task PublishAsync<T>(T message, string queueOrTopicName, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"---> [Gate A4] Sending to Azure Service Bus Queue: '{queueOrTopicName}'");

        var sender = _client.CreateSender(queueOrTopicName);

        var jsonPayload = JsonSerializer.Serialize(message);
        var busMessage = new ServiceBusMessage(jsonPayload)
        {
            ContentType = "application/json",
            MessageId = Guid.NewGuid().ToString()
        };

        // Attach business context into user properties for consumer-side inspection
        if (message is BookingCreatedIntegrationEvent bookingMsg)
        {
            busMessage.ApplicationProperties["BookingId"] = bookingMsg.BookingId;
            busMessage.ApplicationProperties["BusinessId"] = bookingMsg.BusinessId;
        }

        // Add custom telemetry span tags
        Activity.Current?.SetTag("messaging.system", "servicebus");
        Activity.Current?.SetTag("messaging.destination.name", queueOrTopicName);
        Activity.Current?.SetTag("messaging.message_id", busMessage.MessageId);

        _logger.LogInformation(
            "Publishing message {MessageId} to topic/queue {DestinationName}",
            busMessage.MessageId,
            queueOrTopicName);

        await sender.SendMessageAsync(busMessage, cancellationToken);
        Console.WriteLine("---> [Gate A5] Message successfully sent to Azure Service Bus!");
    }
}