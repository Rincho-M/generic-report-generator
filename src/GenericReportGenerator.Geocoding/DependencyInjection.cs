using GenericReportGenerator.Core.Features.Cities.GetCity;
using GenericReportGenerator.Core.Features.Cities.SearchCities;
using OpenTelemetry.Trace;

namespace GenericReportGenerator.Geocoding;

/// <summary>
/// Helper DI methods to use in Program.cs.
/// </summary>
public static class DependencyInjection
{
    public static void AddServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddScoped<SearchCitiesService>();
        services.AddScoped<GetCityService>();
    }

    public static void AddTelemetry(this IServiceCollection services, IConfiguration config)
    {
        services.AddOpenTelemetry()
            .WithTracing(tracingBuilder =>
            {
                tracingBuilder.AddAspNetCoreInstrumentation();
            });
    }
}
