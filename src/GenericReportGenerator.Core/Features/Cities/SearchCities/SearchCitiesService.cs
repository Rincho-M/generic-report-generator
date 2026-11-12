using GenericReportGenerator.Infrastructure.Common;
using GenericReportGenerator.Infrastructure.Features.Cities;
using Microsoft.EntityFrameworkCore;

namespace GenericReportGenerator.Core.Features.Cities.SearchCities;

/// <summary>
/// Service for searching cities in the database. Used by the Geocoding service.
/// </summary>
public class SearchCitiesService
{
    private readonly AppDbContext _dbContext;

    public SearchCitiesService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<City>> SearchCities(string query, int limit, CancellationToken ct)
    {
        string searchName = query.Trim().ToLowerInvariant();

        List<City> cities = await _dbContext.Cities
            .AsNoTracking()
            .Where(city => city.SearchName.StartsWith(searchName))
            .OrderByDescending(city => city.Population)
            .ThenBy(city => city.Id)
            .Take(limit)
            .ToListAsync(ct);

        return cities;
    }
}
