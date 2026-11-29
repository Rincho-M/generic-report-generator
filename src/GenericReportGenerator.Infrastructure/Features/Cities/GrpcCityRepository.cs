using GenericReportGenerator.Contracts.Cities;
using GenericReportGenerator.Infrastructure.Features.Cities.Exceptions;
using Grpc.Core;
using Microsoft.Extensions.Options;
using CityMessage = GenericReportGenerator.Contracts.Cities.City;

namespace GenericReportGenerator.Infrastructure.Features.Cities;

/// <summary>
/// Repository for retrieving cities from the Geocoding gRPC service.
/// </summary>
public class GrpcCityRepository : ICityRepository
{
    private readonly CitiesService.CitiesServiceClient _client;

    private readonly GeocodingOptions _config;

    public GrpcCityRepository(
        CitiesService.CitiesServiceClient client,
        IOptions<GeocodingOptions> config)
    {
        _client = client;
        _config = config.Value;
    }

    /// <summary>
    /// Get city by its GeoNames id.
    /// </summary>
    public async Task<CityInfo> GetById(long id, CancellationToken ct)
    {
        try
        {
            GetCityRequest request = new() { Id = id };
            CityMessage city = await _client.GetCityAsync(request, CreateCallOptions(ct));

            return ToCityInfo(city);
        }
        catch (RpcException exception) when (exception.StatusCode == StatusCode.NotFound)
        {
            throw new CityNotFoundException(id);
        }
        catch (RpcException exception) when (IsCancelledByCaller(exception, ct))
        {
            throw new OperationCanceledException(ct);
        }
    }

    /// <summary>
    /// Search cities by the start of their name.
    /// </summary>
    public async Task<IReadOnlyCollection<CityInfo>> Search(string query, int limit, CancellationToken ct)
    {
        try
        {
            SearchCitiesRequest request = new() { Query = query, Limit = limit };
            SearchCitiesResponse response = await _client.SearchCitiesAsync(request, CreateCallOptions(ct));

            return response.Cities.Select(ToCityInfo).ToList();
        }
        catch (RpcException exception) when (IsCancelledByCaller(exception, ct))
        {
            throw new OperationCanceledException(ct);
        }
    }

    private CallOptions CreateCallOptions(CancellationToken ct)
    {
        return new CallOptions(deadline: DateTime.UtcNow + _config.Timeout, cancellationToken: ct);
    }

    /// <summary>
    /// gRPC client reports caller's cancellation as <see cref="RpcException"/>, but ASP.NET only recognizes
    /// aborted requests by <see cref="OperationCanceledException"/>. Otherwise, they are handled as system errors.
    /// </summary>
    private static bool IsCancelledByCaller(RpcException exception, CancellationToken ct)
    {
        return exception.StatusCode == StatusCode.Cancelled && ct.IsCancellationRequested;
    }

    private static CityInfo ToCityInfo(CityMessage city)
    {
        return new CityInfo(
            city.Id,
            city.Name,
            city.CountryCode,
            string.IsNullOrEmpty(city.Admin1Code) ? null : city.Admin1Code,
            city.Latitude,
            city.Longitude,
            city.Population);
    }
}
