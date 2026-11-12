using FluentValidation;
using GenericReportGenerator.Contracts.Cities;

namespace GenericReportGenerator.Geocoding.Features.Cities.GetCity;

public class GetCityRequestValidator : AbstractValidator<GetCityRequest>
{
    public GetCityRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}
