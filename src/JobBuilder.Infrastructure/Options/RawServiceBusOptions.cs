namespace JobBuilder.Infrastructure.Options;

public sealed class RawServiceBusOptions
{
    public const string SectionName = "ServiceBus:Raw";

    public string ConnectionString { get; set; } = string.Empty;
    public string QueueName { get; set; } = string.Empty;
}
