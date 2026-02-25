using Embrace.Base.Logging.API;
using JobBuilder.Application;
using JobBuilder.Common;
using JobBuilder.Infrastructure;
using JobBuilder.WorkerService.Options;
using JobBuilder.WorkerService.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Options;
using Azure.Messaging.ServiceBus;
using Serilog;

try
{
    Log.Logger = new LoggerConfiguration()
        .WriteTo.Console()
        .Enrich.FromLogContext()
        .CreateBootstrapLogger();

    Log.Information("Starting up JobBuilder Worker Service...");

    var builder = WebApplication.CreateBuilder(args);

    // Setup Serilog + Embrace logging
    builder.AddApiCustomLogging(builder.Configuration);

    // Register Options
    builder.Services.Configure<JobBuilder.WorkerService.Options.ServiceBusOptions>(
        builder.Configuration.GetSection(JobBuilder.WorkerService.Options.ServiceBusOptions.SectionName));

    builder.Services.Configure<JobBuilderApiOptions>(
        builder.Configuration.GetSection(JobBuilderApiOptions.SectionName));

    builder.Services.AddCommon(builder.Configuration);
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // Register ServiceBusClient as Singleton
    builder.Services.AddSingleton(sp =>
    {
        var options = sp.GetRequiredService<IOptions<JobBuilder.WorkerService.Options.ServiceBusOptions>>().Value;
        return new ServiceBusClient(options.ConnectionString);
    });

    // Register HttpClient
    builder.Services.AddHttpClient<JobProcessorWorker>((sp, client) =>
    {
        var options = sp.GetRequiredService<IOptions<JobBuilderApiOptions>>().Value;
        if (!string.IsNullOrWhiteSpace(options.BaseUrl))
        {
            client.BaseAddress = new Uri(options.BaseUrl);
        }
    });

    // Register Worker
    builder.Services.AddHostedService<JobProcessorWorker>();

    var app = builder.Build();

    app.UseApiCustomLogging();

    // Health check endpoint for Azure App Service
    app.MapGet("/", () => "JobBuilder Worker Service is running.");

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "JobBuilder Worker Service failed to start correctly");
}
finally
{
    Log.CloseAndFlush();
}
