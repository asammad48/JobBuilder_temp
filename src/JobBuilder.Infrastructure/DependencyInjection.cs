using System.Net.Http.Headers;
using Azure.Messaging.ServiceBus;
using JobBuilder.Application.Interfaces;
using JobBuilder.Common.Options;
using JobBuilder.Infrastructure.ExternalApi;
using JobBuilder.Infrastructure.Options;
using JobBuilder.Infrastructure.ServiceBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace JobBuilder.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ExternalApiOptions>()
            .Bind(configuration.GetSection(ExternalApiOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.BaseUrl), "ExternalApi:BaseUrl is required.")
            .ValidateOnStart();

        services.AddOptions<ServiceBusOptions>()
            .Bind(configuration.GetSection(ServiceBusOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.ConnectionString), "ServiceBus:ConnectionString is required.")
            .ValidateOnStart();

        services.AddSingleton(sp =>
        {
            var sb = sp.GetRequiredService<IOptions<ServiceBusOptions>>().Value;
            return new ServiceBusClient(sb.ConnectionString);
        });

        services.AddTransient<ServiceBusPublisher>();

        // Part 1 - Job API Changes
        services.AddOptions<RawServiceBusOptions>()
            .Bind(configuration.GetSection(RawServiceBusOptions.SectionName))
            .ValidateOnStart();

        services.AddOptions<AppServiceBusOptions>()
            .Bind(configuration.GetSection(AppServiceBusOptions.SectionName))
            .ValidateOnStart();

        services.AddKeyedSingleton("RawServiceBusClient", (sp, key) =>
        {
            var options = sp.GetRequiredService<IOptions<RawServiceBusOptions>>().Value;
            return new ServiceBusClient(options.ConnectionString);
        });

        services.AddKeyedSingleton("AppServiceBusClient", (sp, key) =>
        {
            var options = sp.GetRequiredService<IOptions<AppServiceBusOptions>>().Value;
            return new ServiceBusClient(options.ConnectionString);
        });

        services.AddSingleton<IRawPublisher, RawPublisher>();
        services.AddSingleton<IAppPublisher, AppPublisher>();

        services.AddHttpClient<IApiClientRepository, ApiClientRepository>((sp, client) =>
            {
                var opts = sp.GetRequiredService<IOptionsMonitor<ExternalApiOptions>>().CurrentValue;

                if (string.IsNullOrWhiteSpace(opts.BaseUrl))
                    throw new InvalidOperationException("ExternalApi:BaseUrl is not configured.");

                client.BaseAddress = new Uri(opts.BaseUrl, UriKind.Absolute);

                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                client.DefaultRequestHeaders.Remove("x-api-key");
                if (!string.IsNullOrWhiteSpace(opts.ApiKey))
                    client.DefaultRequestHeaders.Add("x-api-key", opts.ApiKey);
            });


        return services;
    }
}
