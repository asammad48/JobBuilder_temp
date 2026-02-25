using Azure.Messaging.ServiceBus;
using JobBuilder.Common.Compression;
using JobBuilder.Common.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

namespace JobBuilder.Infrastructure.ServiceBus;

public sealed class ServiceBusPublisher
{
    private readonly ServiceBusClient _client;

    public ServiceBusPublisher([FromKeyedServices("Primary")] ServiceBusClient client)
    {
        _client = client;
    }

    // ✅ Original - untouched
    public async Task SendToQueueAsync(string queueName, string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(queueName))
            throw new ArgumentException("Queue name is required.", nameof(queueName));
        await using var sender = _client.CreateSender(queueName);
        var sbMessage = new ServiceBusMessage(message) { ContentType = "application/json" };
        await sender.SendMessageAsync(sbMessage, cancellationToken);
    }

    // ✅ Original - untouched
    public async Task SendToTopicAsync(string topicName, string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(topicName))
            throw new ArgumentException("Topic name is required.", nameof(topicName));
        await using var sender = _client.CreateSender(topicName);
        var sbMessage = new ServiceBusMessage(message) { ContentType = "application/json" };
        await sender.SendMessageAsync(sbMessage, cancellationToken);
    }

    // ✅ Original - untouched
    public async Task SendToQueueCompressedAsync<T>(
        string queueName,
        T payload,
        CompressionType compressionType = CompressionType.Gzip,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(queueName))
            throw new ArgumentException("Queue name is required.", nameof(queueName));
        await using var sender = _client.CreateSender(queueName);
        var message = ServiceBusMessageFactory.CreateJsonMessage(payload, compressionType);
        await sender.SendMessageAsync(message, cancellationToken);
    }

    // ✅ Original - untouched
    public async Task SendToTopicCompressedAsync<T>(
        string topicName,
        T payload,
        CompressionType compressionType = CompressionType.Gzip,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(topicName))
            throw new ArgumentException("Topic name is required.", nameof(topicName));
        await using var sender = _client.CreateSender(topicName);
        var message = ServiceBusMessageFactory.CreateJsonMessage(payload, compressionType);
        await sender.SendMessageAsync(message, cancellationToken);
    }

    // 🆕 New - receive from queue
    public async Task<string> ReceiveFromQueueAsync(
        string queueName,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(queueName))
            throw new ArgumentException("Queue name is required.", nameof(queueName));

        await using var receiver = _client.CreateReceiver(queueName);
        var message = await receiver.ReceiveMessageAsync(cancellationToken: cancellationToken);

        if (message is null)
            return string.Empty;

        await receiver.CompleteMessageAsync(message, cancellationToken);
        return message.GetJsonBody();
    }

    // 🆕 New - receive from queue deserialized
    public async Task<T?> ReceiveFromQueueAsync<T>(
        string queueName,
        CancellationToken cancellationToken = default)
    {
        var json = await ReceiveFromQueueAsync(queueName, cancellationToken);

        if (string.IsNullOrWhiteSpace(json))
            return default;

        return JsonSerializer.Deserialize<T>(json);
    }

    // 🆕 New - receive from subscription
    public async Task<string> ReceiveFromTopicAsync(
        string topicName,
        string subscriptionName,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(topicName))
            throw new ArgumentException("Topic name is required.", nameof(topicName));
        if (string.IsNullOrWhiteSpace(subscriptionName))
            throw new ArgumentException("Subscription name is required.", nameof(subscriptionName));

        await using var receiver = _client.CreateReceiver(topicName, subscriptionName);
        var message = await receiver.ReceiveMessageAsync(cancellationToken: cancellationToken);

        if (message is null)
            return string.Empty;

        await receiver.CompleteMessageAsync(message, cancellationToken);
        return message.GetJsonBody();
    }

    // 🆕 New - receive from subscription deserialized
    public async Task<T?> ReceiveFromTopicAsync<T>(
        string topicName,
        string subscriptionName,
        CancellationToken cancellationToken = default)
    {
        var json = await ReceiveFromTopicAsync(topicName, subscriptionName, cancellationToken);

        if (string.IsNullOrWhiteSpace(json))
            return default;

        return JsonSerializer.Deserialize<T>(json);
    }
}