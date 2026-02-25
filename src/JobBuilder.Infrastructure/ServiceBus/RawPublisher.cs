using System.Text.Json;
using Azure.Messaging.ServiceBus;
using JobBuilder.Common.DTOs;
using JobBuilder.Application.Interfaces;
using JobBuilder.Infrastructure.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace JobBuilder.Infrastructure.ServiceBus;

public sealed class RawPublisher : IRawPublisher
{
    private readonly ServiceBusSender _sender;

    public RawPublisher([FromKeyedServices("RawServiceBusClient")] ServiceBusClient client, IOptions<RawServiceBusOptions> options)
    {
        _sender = client.CreateSender(options.Value.QueueName);
    }

    public async Task PublishAsync(List<RawDataDto> rawDataList, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(rawDataList);
        var message = new ServiceBusMessage(json);

        await _sender.SendMessageAsync(message, cancellationToken);
    }
}
