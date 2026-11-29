using GenericReportGenerator.Infrastructure.Features.WeatherReports;
using GenericReportGenerator.Infrastructure.Features.WeatherReports.ReportFiles;
using GenericReportGenerator.Infrastructure.Features.WeatherReports.WeatherData;

namespace GenericReportGenerator.Core.Features.WeatherReports.CreateReport;

/// <summary>
/// Generates a weather report Excel file and saves it to file storage.
/// </summary>
public class ReportFileService
{
    private readonly IWeatherDataRepository _weatherRepository;
    private readonly IReportFileRepository _reportFileRepository;
    private readonly ReportFileBuilder _reportFileBuilder;

    public ReportFileService(
        IWeatherDataRepository weatherRepository,
        IReportFileRepository reportFileRepository,
        ReportFileBuilder reportFileBuilder)
    {
        _weatherRepository = weatherRepository;
        _reportFileRepository = reportFileRepository;
        _reportFileBuilder = reportFileBuilder;
    }

    public async Task<string> GenerateAndSave(Report report, CancellationToken ct)
    {
        Coordinates coordinates = new(report.Latitude, report.Longitude);
        IReadOnlyCollection<WeatherDataPoint> weatherData =
            await _weatherRepository.GetWeatherHistory(coordinates, report.FromDate, report.ToDate, ct);

        Stream reportFile = _reportFileBuilder.Build(report.City, report.CountryCode, weatherData);
        string reportFilePath = await _reportFileRepository.Save(report.Id, reportFile);

        return reportFilePath;
    }
}
