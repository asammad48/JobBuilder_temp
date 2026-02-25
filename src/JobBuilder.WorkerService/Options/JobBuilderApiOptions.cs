namespace JobBuilder.WorkerService.Options;

public sealed class JobBuilderApiOptions
{
    public const string SectionName = "JobBuilder.Api";

    public string BaseUrl { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
}
