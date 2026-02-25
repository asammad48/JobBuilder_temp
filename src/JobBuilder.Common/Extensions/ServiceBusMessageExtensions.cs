using System.Text;
using Azure.Messaging.ServiceBus;
using JobBuilder.Common.Compression;
using JobBuilder.Common.Constants;

namespace JobBuilder.Common.Extensions;

public static class ServiceBusMessageExtensions
{
    public static string GetJsonBody(this ServiceBusReceivedMessage message)
    {
        var bodyBytes = message.Body.ToArray();

        if (!message.ApplicationProperties.TryGetValue(ExternalApiConstants.CompressionTypeKey, out var value))
            return Encoding.UTF8.GetString(bodyBytes);

        if (value is not string compression)
            return Encoding.UTF8.GetString(bodyBytes);

        if (!Enum.TryParse<CompressionType>(compression, ignoreCase: true, out var compressionType))
            return Encoding.UTF8.GetString(bodyBytes);

        return CompressionUtility.DecompressToString(bodyBytes, compressionType);
    }
}