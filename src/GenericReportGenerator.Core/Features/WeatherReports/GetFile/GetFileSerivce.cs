using GenericReportGenerator.Infrastructure.Common;
using GenericReportGenerator.Infrastructure.Features.WeatherReports;
using GenericReportGenerator.Infrastructure.Features.WeatherReports.Exceptions;
using GenericReportGenerator.Infrastructure.Features.WeatherReports.ReportFiles;
using Microsoft.EntityFrameworkCore;

namespace GenericReportGenerator.Core.Features.WeatherReports.GetFile;

public class GetFileSerivce
{
    private readonly AppDbContext _dbContext;

    private readonly IReportFileRepository _reportFileRepository;

    private const string _readableNameFormat = "WeatherReport_{0}_{1}_{2:yyyyMMdd}_{3:yyyyMMdd}.xlsx";

    public GetFileSerivce(
        AppDbContext dbContext,
        IReportFileRepository reportFileRepository)
    {
        _dbContext = dbContext;
        _reportFileRepository = reportFileRepository;
    }

    public async Task<ReportFile> GetReportFile(Guid reportId, CancellationToken ct)
    {
        Report report = await _dbContext.WeatherReports
            .AsNoTracking()
            .SingleAsync(report => report.Id == reportId, ct);

        if (report.Status != ReportStatus.Completed)
        {
            throw new ReportNotReadyException(reportId, report.Status);
        }

        ReportFile file = await _reportFileRepository.GetByReportId(reportId);

        file.ReadableFileName = string.Format(_readableNameFormat, report.City, report.CountryCode, report.FromDate, report.ToDate);

        return file;
    }
}
