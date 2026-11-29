using FluentValidation.TestHelper;
using GenericReportGenerator.Api.Features.Cities.SearchCities;

namespace GenericReportGenerator.UnitTests.Api.Cities;

public class SearchCitiesRequestValidatorTests
{
    private SearchCitiesRequestValidator _validator;

    [SetUp]
    public void Setup()
    {
        _validator = new SearchCitiesRequestValidator();
    }

    [TestCase(null)]
    [TestCase("")]
    public void ShouldFail_WhenQueryIsMissing(string? query)
    {
        TestValidationResult<SearchCitiesRequest> result = _validator.TestValidate(new SearchCitiesRequest { Query = query });

        result.ShouldHaveValidationErrorFor(x => x.Query);
    }

    [Test]
    public void ShouldFail_WhenQueryExceedsMaxLength()
    {
        TestValidationResult<SearchCitiesRequest> result = _validator.TestValidate(new SearchCitiesRequest { Query = new string('A', 101) });

        result.ShouldHaveValidationErrorFor(x => x.Query);
    }

    [Test]
    public void ShouldSuccess_WhenLimitIsNotSpecified()
    {
        TestValidationResult<SearchCitiesRequest> result = _validator.TestValidate(new SearchCitiesRequest { Query = "Lon" });

        result.ShouldNotHaveAnyValidationErrors();
    }

    [TestCase(0)]
    [TestCase(51)]
    public void ShouldFail_WhenLimitIsOutOfRange(int limit)
    {
        TestValidationResult<SearchCitiesRequest> result = _validator.TestValidate(new SearchCitiesRequest { Query = "Lon", Limit = limit });

        result.ShouldHaveValidationErrorFor(x => x.Limit);
    }

    [TestCase(1)]
    [TestCase(50)]
    public void ShouldSuccess_WhenLimitIsInRange(int limit)
    {
        TestValidationResult<SearchCitiesRequest> result = _validator.TestValidate(new SearchCitiesRequest { Query = "Lon", Limit = limit });

        result.ShouldNotHaveValidationErrorFor(x => x.Limit);
    }
}
