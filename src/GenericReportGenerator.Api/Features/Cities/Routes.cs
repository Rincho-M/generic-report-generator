using GenericReportGenerator.Api.Features.Cities.SearchCities;

namespace GenericReportGenerator.Api.Features.Cities;

/// <summary>
/// Setup routing for city endpoints.
/// </summary>
public static class Routes
{
    public static void Map(IEndpointRouteBuilder builder)
    {
        RouteGroupBuilder group = builder
            .MapGroup("cities")
            .WithTags("Cities");

        SearchCitiesEndpoint.Map(group);
    }
}
