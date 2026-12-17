using FluentValidation;

namespace Evently.Application.Features.Events.Queries.GetAllEvents;

public class GetAllEventsQueryValidator
    : AbstractValidator<GetEventListQuery>
{
    public GetAllEventsQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0);

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(100);
    }
}