using GenericReportGenerator.Infrastructure.Features.Cities;

namespace GenericReportGenerator.Core.Features.Cities.SearchCities;

/// <summary>
/// Service for searching cities through the Geocoding service. Used by the API.
/// </summary>
public class SearchCitiesProxyService
{
    private readonly ICityRepository _cityRepository;

    public SearchCitiesProxyService(ICityRepository cityRepository)
    {
        _cityRepository = cityRepository;
    }

    public async Task<IReadOnlyCollection<CityInfo>> SearchCities(string query, int limit, CancellationToken ct)
    {
        IReadOnlyCollection<CityInfo> cities = await _cityRepository.Search(query, limit, ct);

        return cities;
    }
}
