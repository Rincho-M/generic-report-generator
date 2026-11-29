namespace GenericReportGenerator.Api.Features.WeatherReports.CreateReport;

public record CreateReportRequest
{
    /// <summary>
    /// Id of the city to request a weather report from. Can be found through the city search endpoint.
    /// </summary>
    /// <example>2643743</example>
    public required long CityId { get; init; }

    /// <summary>
    /// Inclusive lower limit of the requested weather report period. 
    /// </summary>
    public required DateOnly FromDate { get; init; }

    /// <summary>
    /// Inclusive higher limit of the requested weather report period.
    /// </summary>
    public required DateOnly ToDate { get; init; }
}
