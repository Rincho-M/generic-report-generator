namespace GenericReportGenerator.Infrastructure.Features.Cities;

public interface ICityRepository
{
    Task<CityInfo> GetById(long id, CancellationToken ct);

    Task<IReadOnlyCollection<CityInfo>> Search(string query, int limit, CancellationToken ct);
}
