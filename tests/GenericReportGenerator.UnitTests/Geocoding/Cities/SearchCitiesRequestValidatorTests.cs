extern alias GeocodingAlias;

using FluentValidation.TestHelper;
using GenericReportGenerator.Contracts.Cities;
using GeocodingAlias::GenericReportGenerator.Geocoding.Features.Cities.SearchCities;

namespace GenericReportGenerator.UnitTests.Geocoding.Cities;

public class SearchCitiesRequestValidatorTests
{
    private SearchCitiesRequestValidator _validator;

    [SetUp]
    public void Setup()
    {
        _validator = new SearchCitiesRequestValidator();
    }

    [Test]
    public void ShouldFail_WhenQueryIsEmpty()
    {
        SearchCitiesRequest request = new() { Query = "", Limit = 10 };

        _validator.TestValidate(request).ShouldHaveValidationErrorFor(x => x.Query);
    }

    [Test]
    public void ShouldFail_WhenQueryExceedsMaxLength()
    {
        SearchCitiesRequest request = new() { Query = new string('A', 101), Limit = 10 };

        _validator.TestValidate(request).ShouldHaveValidationErrorFor(x => x.Query);
    }

    [TestCase(0)]
    [TestCase(51)]
    public void ShouldFail_WhenLimitIsOutOfRange(int limit)
    {
        SearchCitiesRequest request = new() { Query = "Lon", Limit = limit };

        _validator.TestValidate(request).ShouldHaveValidationErrorFor(x => x.Limit);
    }

    [Test]
    public void ShouldSuccess_WhenRequestIsValid()
    {
        SearchCitiesRequest request = new() { Query = "Lon", Limit = 50 };

        _validator.TestValidate(request).ShouldNotHaveAnyValidationErrors();
    }
}
