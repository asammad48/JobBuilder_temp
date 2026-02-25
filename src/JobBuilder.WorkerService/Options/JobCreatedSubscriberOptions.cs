namespace JobBuilder.WorkerService.Options;

public sealed class JobCreatedSubscriberOptions
{
    public const string SectionName = "JobCreatedSubscriber";

    public bool UseTopic { get; set; }
    public string QueueNameOverride { get; set; } = string.Empty;
    public string TopicNameOverride { get; set; } = string.Empty;
    public string SubscriptionNameOverride { get; set; } = string.Empty;
}
