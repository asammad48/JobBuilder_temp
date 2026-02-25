using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;

namespace JobBuilder.Infrastructure.ServiceBus
{
    public sealed class ServiceBusClientFactory
    {
        private readonly IConfiguration _configuration;
        private readonly Dictionary<string, ServiceBusClient> _clients = new();

        public ServiceBusClientFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public ServiceBusClient GetClient(string name)
        {
            if (_clients.TryGetValue(name, out var client))
                return client;

            var connectionString = _configuration[$"ServiceBus:{name}:ConnectionString"];
            client = new ServiceBusClient(connectionString);

            _clients[name] = client;
            return client;
        }
    }
}
