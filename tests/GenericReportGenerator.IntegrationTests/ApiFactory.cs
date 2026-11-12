using GenericReportGenerator.Contracts.Cities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GenericReportGenerator.IntegrationTests;

/// <summary>
/// Provides an instance of Api project for integration testing scenarios.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly GeocodingFactory _geocodingFactory;

    public ApiFactory(GeocodingFactory geocodingFactory)
    {
        _geocodingFactory = geocodingFactory;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            // Inject the TestContainer connection strings to api config.
            Dictionary<string, string?> overrides = new()
            {
                { "ConnectionStrings:Database", Setup.DbContainer.GetConnectionString() },
                { "RabbitMq:Host", Setup.RabbitContainer.Hostname },
                { "RabbitMq:Port", Setup.RabbitContainer.GetMappedPublicPort(Setup.ApiConfiguration["RabbitMq:Port"]).ToString() },
                { "Geocoding:Url", _geocodingFactory.Server.BaseAddress.ToString() },
            };

            config.AddInMemoryCollection(overrides);
        });

        builder.ConfigureTestServices(services =>
        {
            // Route gRPC calls to the in-process geocoding service.
            services
                .AddGrpcClient<CitiesService.CitiesServiceClient>()
                .ConfigurePrimaryHttpMessageHandler(() => _geocodingFactory.Server.CreateHandler());
        });
    }
}
