namespace GenericReportGenerator.Api.Features.Cities.SearchCities;

public record SearchCitiesResponse
{
    public required IReadOnlyCollection<CityResponse> Cities { get; init; }
}
