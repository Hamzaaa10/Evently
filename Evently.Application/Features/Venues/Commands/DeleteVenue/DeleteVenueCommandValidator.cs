using FluentValidation;

namespace Evently.Application.Features.Venues.Commands.DeleteVenue;

public class DeleteVenueCommandValidator
    : AbstractValidator<DeleteVenueCommand>
{
    public DeleteVenueCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}