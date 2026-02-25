namespace JobBuilder.Infrastructure.Options;

public sealed class AppServiceBusOptions
{
    public const string SectionName = "ServiceBus:App";

    public string ConnectionString { get; set; } = string.Empty;
    public string QueueName { get; set; } = string.Empty;
}
