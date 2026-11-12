using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Flurl;
using GenericReportGenerator.Infrastructure.Features.WeatherReports.WeatherData.Exceptions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GenericReportGenerator.Infrastructure.Features.WeatherReports.WeatherData;

/// <summary>
/// Repository for retrieving weather data from the OpenMeteo API.
/// </summary>
public class OpenMeteoRepository : IWeatherDataRepository
{
    private readonly HttpClient _httpClient;

    private readonly ILogger<OpenMeteoRepository> _logger;

    private readonly OpenMeteoOptions _config;

    private const string DateFormat = "yyyy-MM-dd";

    public OpenMeteoRepository(
        HttpClient httpClient,
        ILogger<OpenMeteoRepository> logger,
        IOptions<OpenMeteoOptions> config)
    {
        _httpClient = httpClient;
        _logger = logger;
        _config = config.Value;
    }

    /// <summary>
    /// Get historic weather data by coordinates from OpenMeteo API and convert it to usable format.
    /// </summary>
    public async Task<IReadOnlyCollection<WeatherDataPoint>> GetWeatherHistory(
        Coordinates coordinates,
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken ct)
    {
        string requestUrl = _config.ArchiveUrl
            .SetQueryParams(new
            {
                latitude = coordinates.Latitude,
                longitude = coordinates.Longitude,
                start_date = fromDate.ToString(DateFormat),
                end_date = toDate.ToString(DateFormat),
                daily = "temperature_2m_max",
                timezone = "auto"
            })
            .ToString();
        ArchiveResponse? response = await _httpClient.GetFromJsonAsync<ArchiveResponse>(requestUrl, ct);

        if (response?.Daily is null ||
            response.Daily.Time is null ||
            response.Daily.MaxTemp is null)
        {
            return Array.Empty<WeatherDataPoint>();
        }

        if (response.Daily.Time.Count != response.Daily.MaxTemp.Count)
        {
            throw new InconsistentWeatherDataException(response.Daily.Time.Count, response.Daily.MaxTemp.Count);
        }

        // Map weird response json structure to row-based objects.
        // OpenMeteo returns objects with arrays like: { time: [d1, d2], temp: [t1, t2] }.
        List<WeatherDataPoint> mappedData = new();
        for (int i = 0; i < response.Daily.Time.Count; i++)
        {
            if (DateOnly.TryParse(response.Daily.Time[i], out DateOnly date))
            {
                mappedData.Add(new WeatherDataPoint()
                {
                    Date = date,
                    MaxTemperature = response.Daily.MaxTemp[i],
                });
            }
        }

        return mappedData;
    }

    #region OpenMeteo responses
    private record ArchiveResponse
    {
        [JsonPropertyName("daily")]
        public DailyWeatherData? Daily { get; init; }
    }

    private record DailyWeatherData
    {
        [JsonPropertyName("time")]
        public IReadOnlyList<string>? Time { get; init; }

        [JsonPropertyName("temperature_2m_max")]
        public IReadOnlyList<double>? MaxTemp { get; init; }
    }
    #endregion
}
