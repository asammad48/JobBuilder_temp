using System.Text.Json.Serialization;

namespace JobBuilder.Common.DTOs;

public class AppJsonDto
{
    [JsonPropertyName("header")]
    public JobHeader Header { get; set; } = default!;

    [JsonPropertyName("body")]
    public JobBody Body { get; set; } = default!;
}

public class JobHeader
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = default!;

    [JsonPropertyName("type")]
    public string Type { get; set; } = default!;

    [JsonPropertyName("spId")]
    public string SpId { get; set; } = default!;
}

public class JobBody
{
    [JsonPropertyName("jobNumber")]
    public string JobNumber { get; set; } = default!;

    [JsonPropertyName("title")]
    public string Title { get; set; } = default!;

    [JsonPropertyName("status")]
    public string Status { get; set; } = default!;

    [JsonPropertyName("systemKeys")]
    public SystemKeys SystemKeys { get; set; } = default!;

    [JsonPropertyName("optionalData")]
    public OptionalData OptionalData { get; set; } = default!;
}

public class SystemKeys
{
    [JsonPropertyName("jobType")]
    public string JobType { get; set; } = default!;

    [JsonPropertyName("jobPackageSortOrder")]
    public int JobPackageSortOrder { get; set; }

    [JsonPropertyName("productionDate")]
    public string ProductionDate { get; set; } = default!;
}

public class OptionalData
{
    [JsonPropertyName("diomNo")]
    public int DiomNo { get; set; }

    [JsonPropertyName("jostNo")]
    public string JostNo { get; set; } = default!;

    [JsonPropertyName("summaries")]
    public Summaries Summaries { get; set; } = default!;

    [JsonPropertyName("salary")]
    public List<SalaryItem> Salary { get; set; } = [];
}

public class Summaries
{
    [JsonPropertyName("subscriptions")]
    public string Subscriptions { get; set; } = default!;

    [JsonPropertyName("products")]
    public string Products { get; set; } = default!;

    [JsonPropertyName("labels")]
    public int Labels { get; set; }

    [JsonPropertyName("keys")]
    public string Keys { get; set; } = default!;

    [JsonPropertyName("homebox")]
    public string Homebox { get; set; } = default!;

    [JsonPropertyName("shop")]
    public string Shop { get; set; } = default!;
}

public class SalaryItem
{
    [JsonPropertyName("sequence")]
    public int Sequence { get; set; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }

    [JsonPropertyName("amount")]
    public double Amount { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; } = default!;
}