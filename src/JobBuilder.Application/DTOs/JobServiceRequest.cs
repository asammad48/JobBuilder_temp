using System.Text.Json.Serialization;

namespace JobBuilder.Common.DTOs;

public class JobServiceRequest
{
    [JsonPropertyName("header")]
    public JobServiceHeader Header { get; set; } = default!;

    [JsonPropertyName("body")]
    public JobServiceBody Body { get; set; } = default!;

    [JsonPropertyName("tasks")]
    public List<JobTask> Tasks { get; set; } = [];
}

// ─── Header ───────────────────────────────────────────────
public class JobServiceHeader
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = default!;

    [JsonPropertyName("type")]
    public string Type { get; set; } = default!;

    [JsonPropertyName("spId")]
    public string SpId { get; set; } = default!;
}

// ─── Body ─────────────────────────────────────────────────
public class JobServiceBody
{
    [JsonPropertyName("jobNumber")]
    public string JobNumber { get; set; } = default!;

    [JsonPropertyName("title")]
    public string Title { get; set; } = default!;

    [JsonPropertyName("status")]
    public string Status { get; set; } = default!;

    [JsonPropertyName("systemKeys")]
    public JobSystemKeys SystemKeys { get; set; } = default!;

    [JsonPropertyName("optionalData")]
    public JobOptionalData OptionalData { get; set; } = default!;

    [JsonPropertyName("roundsmen")]
    public JobRoundsmen Roundsmen { get; set; } = default!;

    [JsonPropertyName("distributionArea")]
    public JobDistributionArea DistributionArea { get; set; } = default!;
}

public class JobRoundsmen
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = default!;

    [JsonPropertyName("name")]
    public string Name { get; set; } = default!;

    [JsonPropertyName("email")]
    public string Email { get; set; } = default!;
}

public class JobDistributionArea
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = default!;
}
public class JobSystemKeys
{
    [JsonPropertyName("diomNo")]
    public int DiomNo { get; set; }

    [JsonPropertyName("jostNo")]
    public string JostNo { get; set; } = default!;

    [JsonPropertyName("jobType")]
    public string JobType { get; set; } = default!;

    [JsonPropertyName("sortOrder")]
    public int SortOrder { get; set; }

    [JsonPropertyName("date")]
    public string Date { get; set; } = default!;
}

public class JobOptionalData
{
    [JsonPropertyName("summaries")]
    public JobSummaries Summaries { get; set; } = default!;

    [JsonPropertyName("salary")]
    public List<JobSalary> Salary { get; set; } = [];
}

public class JobSummaries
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

public class JobSalary
{
    [JsonPropertyName("sequence")]
    public int Sequence { get; set; }

    [JsonPropertyName("quantity")]
    public double Quantity { get; set; }

    [JsonPropertyName("amount")]
    public double Amount { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; } = default!;
}

// ─── Tasks ────────────────────────────────────────────────
public class JobTask
{
    [JsonPropertyName("header")]
    public JobTaskHeader Header { get; set; } = default!;

    [JsonPropertyName("address")]
    public JobTaskAddress Address { get; set; } = default!;

    [JsonPropertyName("recipient")]
    public JobTaskRecipient Recipient { get; set; } = default!;

    [JsonPropertyName("item")]
    public JobTaskItem Item { get; set; } = default!;

    [JsonPropertyName("actions")]
    public List<JobTaskAction> Actions { get; set; } = [];

    [JsonPropertyName("systemKeys")]
    public JobTaskSystemKeys SystemKeys { get; set; } = default!;
}

public class JobTaskHeader
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = default!;

    [JsonPropertyName("sequence")]
    public int Sequence { get; set; }

    [JsonPropertyName("status")]
    public int Status { get; set; }
}

public class JobTaskAddress
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = default!;

    [JsonPropertyName("street")]
    public string Street { get; set; } = default!;

    [JsonPropertyName("number")]
    public string Number { get; set; } = default!;

    [JsonPropertyName("litra")]
    public string Litra { get; set; } = default!;

    [JsonPropertyName("floor")]
    public string Floor { get; set; } = default!;

    [JsonPropertyName("door")]
    public string Door { get; set; } = default!;

    [JsonPropertyName("postalCode")]
    public string PostalCode { get; set; } = default!;

    [JsonPropertyName("city")]
    public string City { get; set; } = default!;

    [JsonPropertyName("location")]
    public JobLocation Location { get; set; } = default!;
}

public class JobLocation
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }
}

public class JobTaskRecipient
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = default!;

    [JsonPropertyName("name")]
    public string Name { get; set; } = default!;
}

public class JobTaskItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = default!;

    [JsonPropertyName("code")]
    public string Code { get; set; } = default!;

    [JsonPropertyName("name")]
    public string Name { get; set; } = default!;

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }

    [JsonPropertyName("additionalInfo")]
    public string AdditionalInfo { get; set; } = default!;
}

public class JobTaskAction
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = default!;

    [JsonPropertyName("locationType")]
    public string? LocationType { get; set; }

    [JsonPropertyName("photoRequired")]
    public bool PhotoRequired { get; set; }

    [JsonPropertyName("barcodeRequired")]
    public bool BarcodeRequired { get; set; }

    [JsonPropertyName("signatureRequired")]
    public bool SignatureRequired { get; set; }
}

public class JobTaskSystemKeys
{
    [JsonPropertyName("ligaId")]
    public string LigaId { get; set; } = default!;

    [JsonPropertyName("subscriptionId")]
    public string SubscriptionId { get; set; } = default!;
}
