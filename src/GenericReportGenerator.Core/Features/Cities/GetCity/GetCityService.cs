using GenericReportGenerator.Infrastructure.Common;
using GenericReportGenerator.Infrastructure.Features.Cities;
using GenericReportGenerator.Infrastructure.Features.Cities.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace GenericReportGenerator.Core.Features.Cities.GetCity;

/// <summary>
/// Service for getting a city from the database. Used by the Geocoding service.
/// </summary>
public class GetCityService
{
    private readonly AppDbContext _dbContext;

    public GetCityService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<City> GetCity(long id, CancellationToken ct)
    {
        City? city = await _dbContext.Cities
            .AsNoTracking()
            .SingleOrDefaultAsync(city => city.Id == id, ct);

        if (city is null)
        {
            throw new CityNotFoundException(id);
        }

        return city;
    }
}
