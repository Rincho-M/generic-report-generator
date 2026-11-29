namespace GenericReportGenerator.Infrastructure.Features.WeatherReports.WeatherData;

public interface IWeatherDataRepository
{
    Task<IReadOnlyCollection<WeatherDataPoint>> GetWeatherHistory(Coordinates coordinates, DateOnly fromDate, DateOnly toDate, CancellationToken ct);
}
