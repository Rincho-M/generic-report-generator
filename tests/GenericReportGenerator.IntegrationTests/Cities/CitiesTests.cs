using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using GenericReportGenerator.Api.Features.Cities.SearchCities;
using Grpc.Core;
using Grpc.Net.Client;
using CitiesGrpc = GenericReportGenerator.Contracts.Cities;

namespace GenericReportGenerator.IntegrationTests.Cities;

public class CitiesTests : BaseTest
{
    [Test]
    public async Task SearchCities_ReturnsMostPopulatedFirst()
    {
        // Act.
        HttpResponseMessage response = await HttpClient.GetAsync("/api/cities?query=lon");

        // Assert.
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        SearchCitiesResponse? responseContent = await response.Content.ReadFromJsonAsync<SearchCitiesResponse>();
        responseContent.Should().NotBeNull();
        responseContent.Cities.Select(city => city.Id).Should().Equal(2643743, 6058560);

        CityResponse london = responseContent.Cities.First();
        london.Name.Should().Be("London");
        london.CountryCode.Should().Be("GB");
        london.Admin1Code.Should().Be("ENG");
        london.Latitude.Should().Be(51.50853);
        london.Longitude.Should().Be(-0.12574);
    }

    [Test]
    public async Task SearchCities_IsCaseInsensitive_AndReturnsCitiesWithSameName()
    {
        // Act.
        HttpResponseMessage response = await HttpClient.GetAsync("/api/cities?query=PARIS");

        // Assert.
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        SearchCitiesResponse? responseContent = await response.Content.ReadFromJsonAsync<SearchCitiesResponse>();
        responseContent.Should().NotBeNull();
        responseContent.Cities.Select(city => city.CountryCode).Should().Equal("FR", "US");
    }

    [Test]
    public async Task SearchCities_RespectsLimit()
    {
        // Act.
        HttpResponseMessage response = await HttpClient.GetAsync("/api/cities?query=lon&limit=1");

        // Assert.
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        SearchCitiesResponse? responseContent = await response.Content.ReadFromJsonAsync<SearchCitiesResponse>();
        responseContent.Should().NotBeNull();
        responseContent.Cities.Should().ContainSingle();
    }

    [Test]
    public async Task SearchCities_NoMatch_ReturnsEmptyList()
    {
        // Act.
        HttpResponseMessage response = await HttpClient.GetAsync("/api/cities?query=NonexistentCityXYZ999");

        // Assert.
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        SearchCitiesResponse? responseContent = await response.Content.ReadFromJsonAsync<SearchCitiesResponse>();
        responseContent.Should().NotBeNull();
        responseContent.Cities.Should().BeEmpty();
    }

    [TestCase("/api/cities")]
    [TestCase("/api/cities?query=")]
    [TestCase("/api/cities?query=lon&limit=51")]
    public async Task SearchCities_InvalidRequest_Returns400(string endpointRoute)
    {
        // Act.
        HttpResponseMessage response = await HttpClient.GetAsync(endpointRoute);

        // Assert.
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task GrpcGetCity_ReturnsCity()
    {
        // Arrange.
        CitiesGrpc.CitiesService.CitiesServiceClient client = CreateGrpcClient();

        // Act.
        CitiesGrpc.City city = await client.GetCityAsync(new CitiesGrpc.GetCityRequest { Id = 2643743 });

        // Assert.
        city.Name.Should().Be("London");
        city.CountryCode.Should().Be("GB");
    }

    [Test]
    public async Task GrpcGetCity_UnknownId_ReturnsNotFound()
    {
        // Arrange.
        CitiesGrpc.CitiesService.CitiesServiceClient client = CreateGrpcClient();

        // Act.
        Func<Task> act = async () => await client.GetCityAsync(new CitiesGrpc.GetCityRequest { Id = 999999999 });

        // Assert.
        RpcException exception = (await act.Should().ThrowAsync<RpcException>()).Which;
        exception.StatusCode.Should().Be(StatusCode.NotFound);
    }

    [Test]
    public async Task GrpcSearchCities_InvalidRequest_ReturnsInvalidArgument()
    {
        // Arrange.
        CitiesGrpc.CitiesService.CitiesServiceClient client = CreateGrpcClient();

        // Act.
        Func<Task> act = async () => await client.SearchCitiesAsync(
            new CitiesGrpc.SearchCitiesRequest { Query = "", Limit = 10 });

        // Assert.
        RpcException exception = (await act.Should().ThrowAsync<RpcException>()).Which;
        exception.StatusCode.Should().Be(StatusCode.InvalidArgument);
    }

    private CitiesGrpc.CitiesService.CitiesServiceClient CreateGrpcClient()
    {
        GrpcChannelOptions options = new() { HttpHandler = GeocodingFactory.Server.CreateHandler() };
        GrpcChannel channel = GrpcChannel.ForAddress(GeocodingFactory.Server.BaseAddress, options);

        return new CitiesGrpc.CitiesService.CitiesServiceClient(channel);
    }
}
