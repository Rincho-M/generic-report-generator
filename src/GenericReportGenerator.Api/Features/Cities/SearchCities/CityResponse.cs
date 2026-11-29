namespace GenericReportGenerator.Api.Features.Cities.SearchCities;

public record CityResponse
{
    public long Id { get; init; }

    public required string Name { get; init; }

    public required string CountryCode { get; init; }

    public string? Admin1Code { get; init; }

    public double Latitude { get; init; }

    public double Longitude { get; init; }

    public long Population { get; init; }
}
