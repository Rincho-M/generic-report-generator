namespace GenericReportGenerator.Infrastructure.Features.Cities;

/// <summary>
/// Container for config section of Geocoding service integration. Part of Options pattern.
/// </summary>
public record GeocodingOptions
{
    public const string SectionName = "Geocoding";

    /// <summary>
    /// Deadline for a single call to the service. Defaults to 5 seconds.
    /// </summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(5);
}
