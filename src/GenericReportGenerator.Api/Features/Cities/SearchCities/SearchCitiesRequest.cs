namespace GenericReportGenerator.Api.Features.Cities.SearchCities;

public record SearchCitiesRequest
{
    /// <summary>
    /// Start of the city name.
    /// </summary>
    /// <example>Lon</example>
    public string? Query { get; init; }

    /// <summary>
    /// Maximum number of returned cities. Defaults to 10.
    /// </summary>
    public int? Limit { get; init; }
}
