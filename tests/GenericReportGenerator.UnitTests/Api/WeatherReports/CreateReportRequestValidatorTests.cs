using FluentValidation.TestHelper;
using GenericReportGenerator.Api.Features.WeatherReports.CreateReport;

namespace GenericReportGenerator.UnitTests.Api.WeatherReports;

public class CreateReportRequestValidatorTests
{
    private CreateReportRequestValidator _validator;
    private CreateReportRequest _validModel;

    [SetUp]
    public void Setup()
    {
        _validator = new CreateReportRequestValidator();
        _validModel = new CreateReportRequest
        {
            CityId = 1,
            FromDate = new DateOnly(2020, 1, 1),
            ToDate = new DateOnly(2020, 1, 5)
        };
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void ShouldFail_WhenCityIdIsNotPositive(long cityId)
    {
        CreateReportRequest model = _validModel with { CityId = cityId };
        TestValidationResult<CreateReportRequest> result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.CityId);
    }

    [Test]
    public void ShouldSuccess_WhenCityIdIsPositive()
    {
        CreateReportRequest model = _validModel with { CityId = 2643743 };
        TestValidationResult<CreateReportRequest> result = _validator.TestValidate(model);

        result.ShouldNotHaveValidationErrorFor(x => x.CityId);
    }

    [Test]
    public void ShouldFail_WhenFromDateIsAfterToDate()
    {
        CreateReportRequest model = _validModel with
        {
            FromDate = new DateOnly(2023, 1, 5),
            ToDate = new DateOnly(2023, 1, 1)
        };

        TestValidationResult<CreateReportRequest> result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.FromDate);
    }

    [Test]
    public void ShouldSuccess_WhenDatesAreEqual()
    {
        CreateReportRequest model = _validModel with
        {
            FromDate = new DateOnly(2023, 1, 1),
            ToDate = new DateOnly(2023, 1, 1)
        };

        TestValidationResult<CreateReportRequest> result = _validator.TestValidate(model);

        result.ShouldNotHaveValidationErrorFor(x => x.FromDate);
    }

    [Test]
    public void ShouldFail_WhenToDateIsInFuture()
    {
        DateOnly tomorrow = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
        CreateReportRequest model = _validModel with { ToDate = tomorrow };

        TestValidationResult<CreateReportRequest> result = _validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.ToDate);
    }

    [Test]
    public void ShouldSuccess_WhenToDateIsToday()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
        CreateReportRequest model = _validModel with { ToDate = today };

        TestValidationResult<CreateReportRequest> result = _validator.TestValidate(model);

        result.ShouldNotHaveValidationErrorFor(x => x.ToDate);
    }
}