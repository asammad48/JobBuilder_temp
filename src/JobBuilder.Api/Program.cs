using JobBuilder.Application;
using JobBuilder.Common;
using JobBuilder.Infrastructure;
using Embrace.Base.Common.API;
using Embrace.Base.Logging.API;
using Embrace.Base.Security.API.Options;
using Embrace.Base.Security.Constants;
using Serilog;

try
{
    Log.Logger = new LoggerConfiguration()
        .WriteTo.Console()
        .Enrich.FromLogContext()
        .CreateBootstrapLogger();

    Log.Information("Starting up JobBuilder API...");

    var builder = WebApplication.CreateBuilder(args);

    SetupHost(builder);
    SetupServices(builder);
    await SetupAppPipeline(builder);
}
catch (Exception ex)
{
    Log.Fatal(ex, "JobBuilder API failed to start correctly");
}
finally
{
    Log.CloseAndFlush();
}

static void SetupHost(WebApplicationBuilder builder)
{
    builder.AddApiCustomLogging(builder.Configuration);
    builder.AddCommonApiServices(
        builder.Configuration,
        securityOptions: new SecurityAddOptions
        {
            AuthenticationOptions = (opt) =>
            {
                opt.DefaultAuthenticateScheme = AuthenticationDefaultSchemes.EntraUserToApiScheme;
            }
        });
}

static void SetupServices(WebApplicationBuilder builder)
{
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    builder.Services.AddCommon(builder.Configuration);
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);
}

static async Task SetupAppPipeline(WebApplicationBuilder builder)
{
    var app = builder.Build();

    app.UseApiCustomLogging();

    app.Logger.LogInformation("Current Environment: {Environment}", app.Environment.EnvironmentName);
    app.Logger.LogInformation("Connection String: {ConnectionString}", builder.Configuration.GetConnectionString("DefaultConnection"));

    if (app.Environment.IsDevelopment() ||
        app.Environment.IsEnvironment("Debug") ||
        app.Environment.IsEnvironment("Test") ||
        app.Environment.IsEnvironment("QA"))
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseRouting();
    app.UseCors(options => options
        .AllowAnyMethod()
        .AllowAnyHeader()
        .WithExposedHeaders("content-disposition")
        .SetIsOriginAllowed(origin => true)
        .AllowAnyOrigin());

    app.UseCommonApiMiddlewares(builder.Configuration);

    app.MapControllers();

    await app.RunAsync();
}