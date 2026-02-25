using System.Net.Http;

namespace JobBuilder.Infrastructure.ExternalApi;

public interface IApiClientRepository
{
    Task<HttpResponseMessage> PostAsync<T>(T payload, CancellationToken cancellationToken = default);
}
