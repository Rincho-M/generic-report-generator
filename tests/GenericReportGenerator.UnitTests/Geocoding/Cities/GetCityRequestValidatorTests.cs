extern alias GeocodingAlias;

using FluentValidation.TestHelper;
using GenericReportGenerator.Contracts.Cities;
using GeocodingAlias::GenericReportGenerator.Geocoding.Features.Cities.GetCity;

namespace GenericReportGenerator.UnitTests.Geocoding.Cities;

public class GetCityRequestValidatorTests
{
    private GetCityRequestValidator _validator;

    [SetUp]
    public void Setup()
    {
        _validator = new GetCityRequestValidator();
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void ShouldFail_WhenIdIsNotPositive(long id)
    {
        GetCityRequest request = new() { Id = id };

        _validator.TestValidate(request).ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Test]
    public void ShouldSuccess_WhenIdIsPositive()
    {
        GetCityRequest request = new() { Id = 2643743 };

        _validator.TestValidate(request).ShouldNotHaveAnyValidationErrors();
    }
}
