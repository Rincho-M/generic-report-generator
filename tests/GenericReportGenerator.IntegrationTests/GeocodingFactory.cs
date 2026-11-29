extern alias GeocodingAlias;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using GeocodingProgram = GeocodingAlias::Program;

namespace GenericReportGenerator.IntegrationTests;

/// <summary>
/// Provides an instance of Geocoding project for integration testing scenarios.
/// </summary>
public class GeocodingFactory : WebApplicationFactory<GeocodingProgram>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            // Inject the TestContainer connection string to geocoding config.
            Dictionary<string, string?> overrides = new()
            {
                { "ConnectionStrings:Database", Setup.DbContainer.GetConnectionString() },
            };

            config.AddInMemoryCollection(overrides);
        });
    }
}
