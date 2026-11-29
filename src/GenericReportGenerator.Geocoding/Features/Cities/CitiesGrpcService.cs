using FluentValidation;
using GenericReportGenerator.Contracts.Cities;
using GenericReportGenerator.Core.Features.Cities.GetCity;
using GenericReportGenerator.Core.Features.Cities.SearchCities;
using Grpc.Core;
using CityEntity = GenericReportGenerator.Infrastructure.Features.Cities.City;

namespace GenericReportGenerator.Geocoding.Features.Cities;

/// <summary>
/// gRPC endpoints for cities.
/// </summary>
public class CitiesGrpcService : CitiesService.CitiesServiceBase
{
    private readonly SearchCitiesService _searchCitiesService;

    private readonly GetCityService _getCityService;

    private readonly IValidator<SearchCitiesRequest> _searchCitiesValidator;

    private readonly IValidator<GetCityRequest> _getCityValidator;

    public CitiesGrpcService(
        SearchCitiesService searchCitiesService,
        GetCityService getCityService,
        IValidator<SearchCitiesRequest> searchCitiesValidator,
        IValidator<GetCityRequest> getCityValidator)
    {
        _searchCitiesService = searchCitiesService;
        _getCityService = getCityService;
        _searchCitiesValidator = searchCitiesValidator;
        _getCityValidator = getCityValidator;
    }

    /// <summary>
    /// Search cities by the start of their name, most populated first.
    /// </summary>
    public override async Task<SearchCitiesResponse> SearchCities(SearchCitiesRequest request, ServerCallContext context)
    {
        await _searchCitiesValidator.ValidateAndThrowAsync(request, context.CancellationToken);

        IReadOnlyCollection<CityEntity> cities =
            await _searchCitiesService.SearchCities(request.Query, request.Limit, context.CancellationToken);

        SearchCitiesResponse response = new();
        response.Cities.AddRange(cities.Select(ToMessage));

        return response;
    }

    /// <summary>
    /// Get city by its GeoNames id.
    /// </summary>
    public override async Task<City> GetCity(GetCityRequest request, ServerCallContext context)
    {
        await _getCityValidator.ValidateAndThrowAsync(request, context.CancellationToken);

        CityEntity city = await _getCityService.GetCity(request.Id, context.CancellationToken);

        return ToMessage(city);
    }

    private static City ToMessage(CityEntity city)
    {
        return new City
        {
            Id = city.Id,
            Name = city.Name,
            CountryCode = city.CountryCode,
            Admin1Code = city.Admin1Code ?? string.Empty,
            Latitude = city.Latitude,
            Longitude = city.Longitude,
            Population = city.Population,
        };
    }
}
