using System.Net.Http.Json;
using JobBuilder.Common.Options;
using Microsoft.Extensions.Options;

namespace JobBuilder.Infrastructure.ExternalApi;

public sealed class ApiClientRepository : IApiClientRepository
{
    private readonly HttpClient _httpClient;
    private readonly IOptionsMonitor<ExternalApiOptions> _options;

    public ApiClientRepository(HttpClient httpClient, IOptionsMonitor<ExternalApiOptions> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public Task<HttpResponseMessage> PostAsync<T>(T payload, CancellationToken cancellationToken = default)
    {
        var endpoint = _options.CurrentValue.Endpoint?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(endpoint))
            throw new InvalidOperationException("ExternalApi:Endpoint is not configured.");

        return _httpClient.PostAsJsonAsync(endpoint, payload!, cancellationToken);
    }
}
