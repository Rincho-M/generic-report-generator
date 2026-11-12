using FluentValidation;
using GenericReportGenerator.Geocoding;
using GenericReportGenerator.Geocoding.ExceptionHandling;
using GenericReportGenerator.Geocoding.Features.Cities;
using GenericReportGenerator.Infrastructure.Common;
using GenericReportGenerator.Shared;
using Serilog;

// Bootstrap logger.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

    // Services.
    IServiceCollection services = builder.Services;

    services.AddSerilog((services, logConfig) => logConfig.ReadFrom.Configuration(builder.Configuration));

    services.AddServices(builder.Configuration);
    services.AddDatabase(builder.Configuration);
    services.AddTelemetry(builder.Configuration);

    services.AddGrpc(options => options.Interceptors.Add<GlobalExceptionInterceptor>());
    services.AddGrpcReflection();
    services.AddGrpcHealthChecks().AddDbContextCheck<AppDbContext>();
    services.AddValidatorsFromAssemblyContaining(typeof(Program), includeInternalTypes: true);

    WebApplication app = builder.Build();

    // Endpoints.
    app.MapGrpcService<CitiesGrpcService>();
    app.MapGrpcHealthChecksService();
    if (app.Environment.IsDevelopment())
    {
        app.MapGrpcReflectionService();
    }

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}
