using System.Text.Json.Serialization;

namespace JobBuilder.Common.DTOs;

public class RawDataDto
{
    [JsonPropertyName("LigaId")]
    public string LigaId { get; set; } = default!;

    [JsonPropertyName("DistributionAreaId")]
    public int DistributionAreaId { get; set; }

    [JsonPropertyName("DistributionAreaName")]
    public string DistributionAreaName { get; set; } = default!;

    [JsonPropertyName("DepoId")]
    public int DepoId { get; set; }

    [JsonPropertyName("DepoName")]
    public string DepoName { get; set; } = default!;

    [JsonPropertyName("DepoStreet")]
    public string DepoStreet { get; set; } = default!;

    [JsonPropertyName("DepoHouseNo")]
    public string DepoHouseNo { get; set; } = default!;

    [JsonPropertyName("DepoHouseNoExt")]
    public string DepoHouseNoExt { get; set; } = default!;

    [JsonPropertyName("DepoZipcode")]
    public string DepoZipcode { get; set; } = default!;

    [JsonPropertyName("DepoCity")]
    public string DepoCity { get; set; } = default!;

    [JsonPropertyName("DepoLatitude")]
    public string DepoLatitude { get; set; } = default!;

    [JsonPropertyName("DepoLongitude")]
    public string DepoLongitude { get; set; } = default!;

    [JsonPropertyName("DistrictNo")]
    public string DistrictNo { get; set; } = default!;

    [JsonPropertyName("DistrictName")]
    public string DistrictName { get; set; } = default!;

    [JsonPropertyName("Transport")]
    public string Transport { get; set; } = default!;

    [JsonPropertyName("DistributonDate")]
    public string DistributonDate { get; set; } = default!;

    [JsonPropertyName("SortKey")]
    public string SortKey { get; set; } = default!;

    [JsonPropertyName("RecipientId")]
    public string RecipientId { get; set; } = default!;

    [JsonPropertyName("RecipientName")]
    public string RecipientName { get; set; } = default!;

    [JsonPropertyName("RecipientStreet")]
    public string RecipientStreet { get; set; } = default!;

    [JsonPropertyName("RecipientHouseNo")]
    public string RecipientHouseNo { get; set; } = default!;

    [JsonPropertyName("RecipientExt")]
    public string RecipientExt { get; set; } = default!;

    [JsonPropertyName("RecipientZipcode")]
    public string RecipientZipcode { get; set; } = default!;

    [JsonPropertyName("RecipientCity")]
    public string RecipientCity { get; set; } = default!;

    [JsonPropertyName("RecipientCountry")]
    public string RecipientCountry { get; set; } = default!;

    [JsonPropertyName("ProductId")]
    public string ProductId { get; set; } = default!;

    [JsonPropertyName("ProductSort")]
    public string ProductSort { get; set; } = default!;

    [JsonPropertyName("ProductCode")]
    public string ProductCode { get; set; } = default!;

    [JsonPropertyName("VariantCode")]
    public string VariantCode { get; set; } = default!;

    [JsonPropertyName("ProductQuantity")]
    public string ProductQuantity { get; set; } = default!;

    [JsonPropertyName("DeliveryCode")]
    public string DeliveryCode { get; set; } = default!;

    [JsonPropertyName("ScheduleCode")]
    public string ScheduleCode { get; set; } = default!;

    [JsonPropertyName("DeliveryInstruction")]
    public string DeliveryInstruction { get; set; } = default!;

    [JsonPropertyName("RecipientLatitude")]
    public string RecipientLatitude { get; set; } = default!;

    [JsonPropertyName("RecipientLongitude")]
    public string RecipientLongitude { get; set; } = default!;

    [JsonPropertyName("RoundsmenId")]
    public string RoundsmenId { get; set; } = default!;

    [JsonPropertyName("RoundsmenName")]
    public string RoundsmenName { get; set; } = default!;

    [JsonPropertyName("RoundsmenEmail")]
    public string RoundsmenEmail { get; set; } = default!;

    [JsonPropertyName("DeliveryReceipt")]
    public string DeliveryReceipt { get; set; } = default!;

    [JsonPropertyName("SegmentId")]
    public string SegmentId { get; set; } = default!;

    [JsonPropertyName("SegmentUuid")]
    public string SegmentUuid { get; set; } = default!;

    [JsonPropertyName("SegmentName")]
    public string SegmentName { get; set; } = default!;

    [JsonPropertyName("RowNo")]
    public int RowNo { get; set; }

    [JsonPropertyName("domIdentifier")]
    public string DomIdentifier { get; set; } = default!;

    [JsonPropertyName("AddressId")]
    public int AddressId { get; set; }

    [JsonPropertyName("Bundle")]
    public string Bundle { get; set; } = default!;

    [JsonPropertyName("DelivererUUID")]
    public string DelivererUUID { get; set; } = default!;

    [JsonPropertyName("Action")]
    public string Action { get; set; } = default!;

    [JsonPropertyName("OrderId")]
    public string OrderId { get; set; } = default!;

    [JsonPropertyName("CalculatedSequence")]
    public int CalculatedSequence { get; set; }
}