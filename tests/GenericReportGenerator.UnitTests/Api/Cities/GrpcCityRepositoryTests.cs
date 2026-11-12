using FluentAssertions;
using GenericReportGenerator.Contracts.Cities;
using GenericReportGenerator.Infrastructure.Features.Cities;
using GenericReportGenerator.Infrastructure.Features.Cities.Exceptions;
using Grpc.Core;
using Microsoft.Extensions.Options;
using NSubstitute;
using CityMessage = GenericReportGenerator.Contracts.Cities.City;

namespace GenericReportGenerator.UnitTests.Api.Cities;

public class GrpcCityRepositoryTests
{
    private CitiesService.CitiesServiceClient _client;

    private GrpcCityRepository _repository;

    private readonly GeocodingOptions _options = new()
    {
        Timeout = TimeSpan.FromSeconds(5),
    };

    [SetUp]
    public void Setup()
    {
        _client = Substitute.For<CitiesService.CitiesServiceClient>();
        _repository = new GrpcCityRepository(_client, Options.Create(_options));
    }

    [Test]
    public async Task GetById_ShouldMapCity_AndSetDeadline()
    {
        // Arrange.
        CallOptions usedOptions = default;
        CityMessage city = new()
        {
            Id = 1,
            Name = "London",
            CountryCode = "GB",
            Admin1Code = "ENG",
            Latitude = 51.5,
            Longitude = -0.1,
            Population = 100,
        };
        _client
            .GetCityAsync(Arg.Is<GetCityRequest>(r => r.Id == 1), Arg.Do<CallOptions>(o => usedOptions = o))
            .Returns(CreateCall(Task.FromResult(city)));

        // Act.
        CityInfo result = await _repository.GetById(1, CancellationToken.None);

        // Assert.
        result.Should().Be(new CityInfo(1, "London", "GB", "ENG", 51.5, -0.1, 100));
        usedOptions.Deadline.Should().BeCloseTo(DateTime.UtcNow + _options.Timeout, TimeSpan.FromSeconds(2));
    }

    [Test]
    public async Task GetById_ShouldMapEmptyAdmin1CodeToNull()
    {
        // Arrange.
        CityMessage city = new() { Id = 1, Name = "Monaco", CountryCode = "MC" };
        _client
            .GetCityAsync(Arg.Any<GetCityRequest>(), Arg.Any<CallOptions>())
            .Returns(CreateCall(Task.FromResult(city)));

        // Act.
        CityInfo result = await _repository.GetById(1, CancellationToken.None);

        // Assert.
        result.Admin1Code.Should().BeNull();
    }

    [Test]
    public async Task GetById_ShouldThrowCityNotFoundException_WhenStatusIsNotFound()
    {
        // Arrange.
        StubGetCityFailure(StatusCode.NotFound);

        // Act.
        Func<Task> act = () => _repository.GetById(1, CancellationToken.None);

        // Assert.
        await act.Should().ThrowAsync<CityNotFoundException>();
    }

    [TestCase(StatusCode.Unavailable)]
    [TestCase(StatusCode.DeadlineExceeded)]
    [TestCase(StatusCode.Internal)]
    public async Task GetById_ShouldPassThroughException_WhenStatusIsOther(StatusCode statusCode)
    {
        // Arrange.
        StubGetCityFailure(statusCode);

        // Act.
        Func<Task> act = () => _repository.GetById(1, CancellationToken.None);

        // Assert.
        (await act.Should().ThrowAsync<RpcException>()).Which.StatusCode.Should().Be(statusCode);
    }

    [Test]
    public async Task Search_ShouldSendQueryAndLimit_AndMapCities()
    {
        // Arrange.
        SearchCitiesResponse response = new();
        response.Cities.Add(new CityMessage { Id = 1, Name = "London", CountryCode = "GB" });
        response.Cities.Add(new CityMessage { Id = 2, Name = "Londrina", CountryCode = "BR" });
        _client
            .SearchCitiesAsync(Arg.Is<SearchCitiesRequest>(r => r.Query == "lon" && r.Limit == 5), Arg.Any<CallOptions>())
            .Returns(CreateCall(Task.FromResult(response)));

        // Act.
        IReadOnlyCollection<CityInfo> result = await _repository.Search("lon", 5, CancellationToken.None);

        // Assert.
        result.Select(city => city.Id).Should().Equal(1, 2);
    }

    [Test]
    public async Task GetById_ShouldThrowOperationCanceled_WhenCancelledByCaller()
    {
        // Arrange.
        using CancellationTokenSource cts = new();
        await cts.CancelAsync();
        StubGetCityFailure(StatusCode.Cancelled);

        // Act.
        Func<Task> act = () => _repository.GetById(1, cts.Token);

        // Assert.
        (await act.Should().ThrowAsync<OperationCanceledException>()).Which.CancellationToken.Should().Be(cts.Token);
    }

    [Test]
    public async Task GetById_ShouldPassThroughException_WhenCancelledNotByCaller()
    {
        // Arrange.
        StubGetCityFailure(StatusCode.Cancelled);

        // Act.
        Func<Task> act = () => _repository.GetById(1, CancellationToken.None);

        // Assert.
        (await act.Should().ThrowAsync<RpcException>()).Which.StatusCode.Should().Be(StatusCode.Cancelled);
    }

    [Test]
    public async Task Search_ShouldThrowOperationCanceled_WhenCancelledByCaller()
    {
        // Arrange.
        using CancellationTokenSource cts = new();
        await cts.CancelAsync();
        StubSearchCitiesFailure(StatusCode.Cancelled);

        // Act.
        Func<Task> act = () => _repository.Search("lon", 5, cts.Token);

        // Assert.
        (await act.Should().ThrowAsync<OperationCanceledException>()).Which.CancellationToken.Should().Be(cts.Token);
    }

    [Test]
    public async Task Search_ShouldPassThroughException_WhenCancelledNotByCaller()
    {
        // Arrange.
        StubSearchCitiesFailure(StatusCode.Cancelled);

        // Act.
        Func<Task> act = () => _repository.Search("lon", 5, CancellationToken.None);

        // Assert.
        (await act.Should().ThrowAsync<RpcException>()).Which.StatusCode.Should().Be(StatusCode.Cancelled);
    }

    #region Helpers

    private void StubGetCityFailure(StatusCode statusCode)
    {
        _client
            .GetCityAsync(Arg.Any<GetCityRequest>(), Arg.Any<CallOptions>())
            .Returns(CreateCall(Task.FromException<CityMessage>(new RpcException(new Status(statusCode, "")))));
    }

    private void StubSearchCitiesFailure(StatusCode statusCode)
    {
        _client
            .SearchCitiesAsync(Arg.Any<SearchCitiesRequest>(), Arg.Any<CallOptions>())
            .Returns(CreateCall(Task.FromException<SearchCitiesResponse>(new RpcException(new Status(statusCode, "")))));
    }

    private static AsyncUnaryCall<T> CreateCall<T>(Task<T> response)
    {
        return new AsyncUnaryCall<T>(
            response,
            Task.FromResult(new Metadata()),
            () => Status.DefaultSuccess,
            () => new Metadata(),
            () => { });
    }

    #endregion
}
