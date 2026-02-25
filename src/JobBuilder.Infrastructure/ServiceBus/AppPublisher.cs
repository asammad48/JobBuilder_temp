using System.Text.Json;
using Azure.Messaging.ServiceBus;
using JobBuilder.Common.DTOs;
using JobBuilder.Application.Interfaces;
using JobBuilder.Infrastructure.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace JobBuilder.Infrastructure.ServiceBus;

public sealed class AppPublisher : IAppPublisher
{
    private readonly ServiceBusSender _sender;

    public AppPublisher([FromKeyedServices("AppServiceBusClient")] ServiceBusClient client, IOptions<AppServiceBusOptions> options)
    {
        _sender = client.CreateSender(options.Value.QueueName);
    }

    public async Task PublishAsync(JobServiceRequest appData, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(appData);
        var message = new ServiceBusMessage(json);

        await _sender.SendMessageAsync(message, cancellationToken);
    }
}
