using GenericReportGenerator.Api.ExceptionHandling;
using GenericReportGenerator.Contracts.Cities;
using GenericReportGenerator.Core.Common.Outbox;
using GenericReportGenerator.Core.Features.Cities.SearchCities;
using GenericReportGenerator.Core.Features.WeatherReports.CreateReport;
using GenericReportGenerator.Core.Features.WeatherReports.GetFile;
using GenericReportGenerator.Core.Features.WeatherReports.GetReport;
using GenericReportGenerator.Infrastructure.Common.Outbox;
using GenericReportGenerator.Infrastructure.Features.Cities;
using GenericReportGenerator.Infrastructure.Features.WeatherReports.ReportFiles;
using GenericReportGenerator.Shared;
using MassTransit.Logging;
using Microsoft.AspNetCore.HttpOverrides;
using OpenTelemetry.Trace;

namespace GenericReportGenerator.Api;

/// <summary>
/// Helper DI methods to use in Program.cs.
/// </summary>
public static class DependencyInjection
{
    public static void MapEndpoints(this IEndpointRouteBuilder builder)
    {
        RouteGroupBuilder group = builder.MapGroup("api");

        group.WithMetadata(new ProducesResponseTypeMetadata(
            StatusCodes.Status400BadRequest,
            typeof(ValidationErrorResponse),
            ["application/json"]));

        group.WithMetadata(new ProducesResponseTypeMetadata(
            StatusCodes.Status422UnprocessableEntity,
            typeof(DetailErrorResponse),
            ["application/json"]));

        group.WithMetadata(new ProducesResponseTypeMetadata(
            StatusCodes.Status500InternalServerError,
            typeof(DetailErrorResponse),
            ["application/json"]));

        Features.WeatherReports.Routes.Map(group);
        Features.Cities.Routes.Map(group);
    }

    public static void AddServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddScoped<QueueReportService>();
        services.AddScoped<GetReportService>();
        services.AddScoped<GetFileSerivce>();
        services.AddScoped<SearchCitiesProxyService>();
    }

    public static void AddRepositories(this IServiceCollection services, IConfiguration config)
    {
        services.AddScoped<IReportFileRepository, ReportFileRepository>();
    }

    public static void AddIntegrations(this IServiceCollection services, IConfiguration config)
    {
        services.AddGrpcClient<CitiesService.CitiesServiceClient>(options =>
        {
            options.Address = new Uri(config.GetRequiredValue("Geocoding:Url"));
        });
        services.AddScoped<ICityRepository, GrpcCityRepository>();
    }

    public static void AddOptions(this IServiceCollection services, IConfiguration config)
    {
        IConfigurationSection reportFilesSection = config.GetSection(ReportFilesOptions.SectionName);
        services.Configure<ReportFilesOptions>(reportFilesSection);
        IConfigurationSection geocodingSection = config.GetSection(GeocodingOptions.SectionName);
        services.Configure<GeocodingOptions>(geocodingSection);
    }

    public static void AddOutbox(this IServiceCollection services, IConfiguration config)
    {
        IConfigurationSection outboxSection = config.GetSection(OutboxOptions.SectionName);
        services.Configure<OutboxOptions>(outboxSection);
        services.AddHostedService<OutboxDispatcher>();
    }

    public static void AddTelemetry(this IServiceCollection services, IConfiguration config)
    {
        services.AddOpenTelemetry()
            .WithTracing(tracingBuilder =>
            {
                tracingBuilder
                    .AddHttpClientInstrumentation()
                    .AddAspNetCoreInstrumentation()
                    .AddSource(DiagnosticHeaders.DefaultListenerName);
            });
    }

    public static void AddCors(this IServiceCollection services, IConfiguration config)
    {
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(corsPolicy =>
            {
                string[] origins = config.GetRequiredArray("Cors:AllowedOrigins");
                corsPolicy
                    .WithOrigins(origins)
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
            });
        });
    }

    /// <summary>
    /// For tls termination support in case of using reverse proxy.
    /// </summary>
    public static void AddForwardedHeaders(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        });
    }
}
