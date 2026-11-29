using FluentValidation;

namespace GenericReportGenerator.Api.Features.Cities.SearchCities;

public class SearchCitiesRequestValidator : AbstractValidator<SearchCitiesRequest>
{
    public SearchCitiesRequestValidator()
    {
        RuleFor(x => x.Query)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, 50);
    }
}
