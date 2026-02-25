using System.Net.Http.Json;
using System.Text.Json;
using Azure.Messaging.ServiceBus;
using JobBuilder.Common.DTOs;
using JobBuilder.WorkerService.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JobBuilder.WorkerService.Services;

public sealed class JobProcessorWorker : BackgroundService
{
    private readonly ILogger<JobProcessorWorker> _logger;
    private readonly ServiceBusClient _serviceBusClient;
    private readonly HttpClient _httpClient;
    private readonly ServiceBusOptions _sbOptions;
    private readonly JobBuilderApiOptions _apiOptions;
    private ServiceBusProcessor? _processor;

    public JobProcessorWorker(
        ILogger<JobProcessorWorker> logger,
        ServiceBusClient serviceBusClient,
        HttpClient httpClient,
        IOptions<ServiceBusOptions> sbOptions,
        IOptions<JobBuilderApiOptions> apiOptions)
    {
        _logger = logger;
        _serviceBusClient = serviceBusClient;
        _httpClient = httpClient;
        _sbOptions = sbOptions.Value;
        _apiOptions = apiOptions.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _processor = _serviceBusClient.CreateProcessor(_sbOptions.QueueName, new ServiceBusProcessorOptions());

        _processor.ProcessMessageAsync += MessageHandler;
        _processor.ProcessErrorAsync += ErrorHandler;

        _logger.LogInformation("Starting Service Bus Processor for queue: {QueueName}", _sbOptions.QueueName);
        await _processor.StartProcessingAsync(stoppingToken);

        // Keep the service running until cancellation is requested
        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Service Bus Processor stopping due to cancellation.");
        }
    }

    private async Task MessageHandler(ProcessMessageEventArgs args)
    {
        try
        {
            var body = args.Message.Body.ToString();
            _logger.LogInformation("Received message: {MessageId}", args.Message.MessageId);

            var jobRequest = JsonSerializer.Deserialize<JobServiceRequest>(body);
            if (jobRequest == null)
            {
                _logger.LogWarning("Message {MessageId} deserialized to null", args.Message.MessageId);
                await args.AbandonMessageAsync(args.Message, cancellationToken: args.CancellationToken);
                return;
            }

            var response = await _httpClient.PostAsJsonAsync(_apiOptions.Endpoint, jobRequest, args.CancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Successfully processed message {MessageId}", args.Message.MessageId);
                await args.CompleteMessageAsync(args.Message, args.CancellationToken);
            }
            else
            {
                _logger.LogWarning("API call failed for message {MessageId}. Status: {StatusCode}", args.Message.MessageId, response.StatusCode);
                await args.AbandonMessageAsync(args.Message, cancellationToken: args.CancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message {MessageId}", args.Message.MessageId);
            // Don't rethrow, abandon the message
            try
            {
                await args.AbandonMessageAsync(args.Message);
            }
            catch (Exception abandonEx)
            {
                _logger.LogError(abandonEx, "Failed to abandon message {MessageId}", args.Message.MessageId);
            }
        }
    }

    private Task ErrorHandler(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Service Bus Processor error. Entity Path: {EntityPath}", args.EntityPath);
        return Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_processor != null)
        {
            await _processor.StopProcessingAsync(cancellationToken);
            await _processor.DisposeAsync();
        }
        await base.StopAsync(cancellationToken);
    }
}
