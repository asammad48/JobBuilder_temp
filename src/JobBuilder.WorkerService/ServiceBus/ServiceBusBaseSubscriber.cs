using Azure.Messaging.ServiceBus;
using JobBuilder.Common.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace JobBuilder.WorkerService.ServiceBus;

public abstract class ServiceBusBaseSubscriber : BackgroundService
{
    private readonly ServiceBusClient _client;
    private readonly IOptionsMonitor<ServiceBusOptions> _serviceBusOptions;
    private readonly ILogger _logger;
    private ServiceBusProcessor? _processor;

    private static readonly AsyncLocal<IServiceProvider?> ScopedProvider = new();

    protected ServiceBusBaseSubscriber(
        ServiceBusClient client,
        IOptionsMonitor<ServiceBusOptions> serviceBusOptions,
        IServiceScopeFactory scopeFactory,
        ILogger logger)
    {
        _client = client;
        _serviceBusOptions = serviceBusOptions;
        ScopeFactory = scopeFactory;
        _logger = logger;
    }

    protected IServiceScopeFactory ScopeFactory { get; }

    protected IServiceProvider Services
        => ScopedProvider.Value ?? throw new InvalidOperationException("Scoped services are not available outside message processing.");

    protected abstract ServiceBusProcessor CreateProcessor(ServiceBusClient client, ServiceBusOptions options);

    protected abstract Task ProcessMessageAsync(ProcessMessageEventArgs args);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var options = _serviceBusOptions.CurrentValue;

        _processor = CreateProcessor(_client, options);
        _processor.ProcessMessageAsync += OnProcessMessageAsync;
        _processor.ProcessErrorAsync += OnProcessErrorAsync;

        _logger.LogInformation("Starting Service Bus processor for {Subscriber}...", GetType().Name);
        await _processor.StartProcessingAsync(stoppingToken);
    }

    private async Task OnProcessMessageAsync(ProcessMessageEventArgs args)
    {
        using var scope = ScopeFactory.CreateScope();
        ScopedProvider.Value = scope.ServiceProvider;

        try
        {
            await ProcessMessageAsync(args);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Message processing failed in {Subscriber}. Abandoning message. MessageId={MessageId}",
                GetType().Name, args.Message.MessageId);

            try
            {
                await args.AbandonMessageAsync(args.Message, cancellationToken: args.CancellationToken);
            }
            catch (Exception abandonEx)
            {
                _logger.LogError(abandonEx, "Failed to abandon message. MessageId={MessageId}", args.Message.MessageId);
            }
        }
        finally
        {
            ScopedProvider.Value = null;
        }
    }

    private Task OnProcessErrorAsync(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception,
            "Service Bus error. EntityPath={EntityPath} ErrorSource={ErrorSource} Namespace={Namespace}",
            args.EntityPath, args.ErrorSource, args.FullyQualifiedNamespace);

        return Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_processor is not null)
        {
            _logger.LogInformation("Stopping Service Bus processor for {Subscriber}...", GetType().Name);
            await _processor.StopProcessingAsync(cancellationToken);
            await _processor.DisposeAsync();
        }

        await base.StopAsync(cancellationToken);
    }

    protected static ServiceBusProcessorOptions DefaultProcessorOptions() => new()
    {
        AutoCompleteMessages = false,
        ReceiveMode = ServiceBusReceiveMode.PeekLock,
        MaxConcurrentCalls = 10,
        PrefetchCount = 20
    };
}
