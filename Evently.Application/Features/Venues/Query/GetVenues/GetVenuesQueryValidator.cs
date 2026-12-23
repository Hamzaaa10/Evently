using FluentValidation;

namespace Evently.Application.Features.Venues.Queries.GetVenues;

public class GetVenuesQueryValidator : AbstractValidator<GetVenuesQuery>
{
    public GetVenuesQueryValidator()
    {
        AddBasicValidationRules();
    }


    public void AddBasicValidationRules()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(100);
    }
}