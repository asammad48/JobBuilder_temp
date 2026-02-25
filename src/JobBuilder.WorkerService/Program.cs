using Embrace.Base.Logging.API;
using JobBuilder.Application;
using JobBuilder.Common;
using JobBuilder.Infrastructure;
using JobBuilder.WorkerService.Options;
using JobBuilder.WorkerService.ServiceBus;
using Microsoft.AspNetCore.Builder;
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

    builder.Services.Configure<JobCreatedSubscriberOptions>(
        builder.Configuration.GetSection(JobCreatedSubscriberOptions.SectionName));

    builder.Services.AddCommon(builder.Configuration);
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddHostedService<JobCreatedSubscriber>();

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