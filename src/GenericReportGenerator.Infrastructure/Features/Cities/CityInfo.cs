namespace GenericReportGenerator.Infrastructure.Features.Cities;

/// <summary>
/// City data returned by <see cref="ICityRepository"/>.
/// </summary>
public record CityInfo(
    long Id,
    string Name,
    string CountryCode,
    string? Admin1Code,
    double Latitude,
    double Longitude,
    long Population);
