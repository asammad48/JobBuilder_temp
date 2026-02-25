using Azure.Messaging.ServiceBus;
using JobBuilder.Common.Compression;
using JobBuilder.Common.Constants;
using System.IO.Compression;
using System.Text;
using System.Text.Json;

namespace JobBuilder.Common.Extensions;

public static class ServiceBusMessageFactory
{
    public static ServiceBusMessage CreateJsonMessage<T>(
        T payload,
        CompressionType? compressionType = null,
        CompressionLevel compressionLevel = CompressionLevel.Optimal)
    {
        var json = JsonSerializer.Serialize(payload);

        byte[] bodyBytes;

        if (compressionType.HasValue)
        {
            bodyBytes = CompressionUtility.CompressString(json, compressionType.Value, compressionLevel);
        }
        else
        {
            bodyBytes = Encoding.UTF8.GetBytes(json);
        }

        var message = new ServiceBusMessage(bodyBytes);
        message.ContentType = ExternalApiConstants.JsonContentType;

        if (compressionType.HasValue)
        {
            message.ApplicationProperties[ExternalApiConstants.CompressionTypeKey] = compressionType.Value.ToString();
        }

        return message;
    }
}