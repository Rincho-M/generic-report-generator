using FluentValidation;
using GenericReportGenerator.Core.Features.Cities.SearchCities;
using GenericReportGenerator.Infrastructure.Features.Cities;

namespace GenericReportGenerator.Api.Features.Cities.SearchCities;

public static class SearchCitiesEndpoint
{
    private const int DefaultLimit = 10;

    public static void Map(IEndpointRouteBuilder builder)
    {
        builder.MapGet(string.Empty, SearchCities)
            .WithName(nameof(SearchCitiesEndpoint));
    }

    /// <summary>
    /// Search cities by the start of their name, most populated first.
    /// </summary>
    public static async Task<IResult> SearchCities(
        [AsParameters] SearchCitiesRequest request,
        IValidator<SearchCitiesRequest> validator,
        SearchCitiesProxyService searchCitiesService,
        CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(request, ct);

        IReadOnlyCollection<CityInfo> cities =
            await searchCitiesService.SearchCities(request.Query!, request.Limit ?? DefaultLimit, ct);

        SearchCitiesResponse response = new()
        {
            Cities =
            [
                .. cities
                    .Select(city => new CityResponse
                    {
                        Id = city.Id,
                        Name = city.Name,
                        CountryCode = city.CountryCode,
                        Admin1Code = city.Admin1Code,
                        Latitude = city.Latitude,
                        Longitude = city.Longitude,
                        Population = city.Population,
                    })
            ]
        };

        return Results.Ok(response);
    }
}
