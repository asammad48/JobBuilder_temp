using System.IO.Compression;
using System.Text;

namespace JobBuilder.Common.Compression;

public static class CompressionUtility
{
    public static byte[] CompressString(
        string text,
        CompressionType compressionType = CompressionType.Gzip,
        CompressionLevel compressionLevel = CompressionLevel.Optimal)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Input text cannot be null or whitespace.", nameof(text));

        var inputBytes = Encoding.UTF8.GetBytes(text);

        using var outputStream = new MemoryStream();

        Stream compressionStream = compressionType switch
        {
            CompressionType.Gzip => new GZipStream(outputStream, compressionLevel, leaveOpen: true),
            CompressionType.Brotli => new BrotliStream(outputStream, compressionLevel, leaveOpen: true),
            _ => throw new NotSupportedException($"Compression type {compressionType} not supported")
        };

        using (compressionStream)
        {
            compressionStream.Write(inputBytes, 0, inputBytes.Length);
        }

        return outputStream.ToArray();
    }

    public static string DecompressToString(
        byte[] compressedBytes,
        CompressionType compressionType = CompressionType.Gzip)
    {
        if (compressedBytes == null || compressedBytes.Length == 0)
            throw new ArgumentException("Compressed bytes cannot be null or empty.", nameof(compressedBytes));

        using var inputStream = new MemoryStream(compressedBytes);

        Stream decompressionStream = compressionType switch
        {
            CompressionType.Gzip => new GZipStream(inputStream, CompressionMode.Decompress),
            CompressionType.Brotli => new BrotliStream(inputStream, CompressionMode.Decompress),
            _ => throw new NotSupportedException($"Compression type {compressionType} not supported")
        };

        using (decompressionStream)
        using (var reader = new StreamReader(decompressionStream, Encoding.UTF8))
        {
            return reader.ReadToEnd();
        }
    }
}