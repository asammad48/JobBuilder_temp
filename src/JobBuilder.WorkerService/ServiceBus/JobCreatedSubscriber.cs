using System.Net.Http;
using Azure.Messaging.ServiceBus;
using JobBuilder.Common.Options;
using JobBuilder.Infrastructure.ExternalApi;
using JobBuilder.WorkerService.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JobBuilder.WorkerService.ServiceBus;

public sealed class JobCreatedSubscriber : ServiceBusBaseSubscriber
{
    private readonly ILogger<JobCreatedSubscriber> _logger;
    private readonly IOptionsMonitor<JobCreatedSubscriberOptions> _subscriberOptions;

    public JobCreatedSubscriber(
        ServiceBusClient client,
        IOptionsMonitor<ServiceBusOptions> serviceBusOptions,
        IOptionsMonitor<JobCreatedSubscriberOptions> subscriberOptions,
        IServiceScopeFactory scopeFactory,
        ILogger<JobCreatedSubscriber> logger)
        : base(client, serviceBusOptions, scopeFactory, logger)
    {
        _logger = logger;
        _subscriberOptions = subscriberOptions;
    }

    protected override ServiceBusProcessor CreateProcessor(ServiceBusClient client, ServiceBusOptions options)
    {
        var sub = _subscriberOptions.CurrentValue;

        if (sub.UseTopic)
        {
            var topic = string.IsNullOrWhiteSpace(sub.TopicNameOverride) ? options.TopicName : sub.TopicNameOverride;
            var subscription = string.IsNullOrWhiteSpace(sub.SubscriptionNameOverride) ? options.SubscriptionName : sub.SubscriptionNameOverride;

            if (string.IsNullOrWhiteSpace(topic) || string.IsNullOrWhiteSpace(subscription))
                throw new InvalidOperationException("ServiceBus TopicName/SubscriptionName is required when JobCreatedSubscriber:UseTopic=true.");

            _logger.LogInformation("JobCreatedSubscriber listening on Topic={Topic} Subscription={Subscription}", topic, subscription);
            return client.CreateProcessor(topic, subscription, DefaultProcessorOptions());
        }

        var queue = string.IsNullOrWhiteSpace(sub.QueueNameOverride) ? options.QueueName : sub.QueueNameOverride;
        if (string.IsNullOrWhiteSpace(queue))
            throw new InvalidOperationException("ServiceBus QueueName is required when JobCreatedSubscriber:UseTopic=false.");

        _logger.LogInformation("JobCreatedSubscriber listening on Queue={Queue}", queue);
        return client.CreateProcessor(queue, DefaultProcessorOptions());
    }

    protected override async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        var body = args.Message.Body.ToString();

        if (string.IsNullOrWhiteSpace(body))
        {
            _logger.LogWarning("Received empty message body. Completing. MessageId={MessageId}", args.Message.MessageId);
            await args.CompleteMessageAsync(args.Message, args.CancellationToken);
            return;
        }

        var api = Services.GetRequiredService<IApiClientRepository>();

        HttpResponseMessage response;
        try
        {
            response = await api.PostAsync(new { message = body, messageId = args.Message.MessageId }, args.CancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "External API call threw exception. MessageId={MessageId}", args.Message.MessageId);
            throw;
        }

        if (!response.IsSuccessStatusCode)
        {
            var payload = await response.Content.ReadAsStringAsync(args.CancellationToken);
            _logger.LogWarning("External API returned non-success. Status={StatusCode} Body={Body} MessageId={MessageId}",
                (int)response.StatusCode, payload, args.Message.MessageId);
            response.EnsureSuccessStatusCode();
        }

        await args.CompleteMessageAsync(args.Message, args.CancellationToken);
        _logger.LogInformation("Processed and completed message. MessageId={MessageId}", args.Message.MessageId);
    }
}
