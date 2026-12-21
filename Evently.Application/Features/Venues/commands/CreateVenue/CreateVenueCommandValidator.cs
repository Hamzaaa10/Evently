using Evently.Application.Abstractions.Persistence;
using FluentValidation;

namespace Evently.Application.Features.Venues.Commands.CreateVenue;

public class CreateVenueCommandValidator
    : AbstractValidator<CreateVenueCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateVenueCommandValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        AddBasicValidationRules();
        AddCustomValidationRules();
    }
    public void AddBasicValidationRules()
    {
        RuleFor(x => x.Name)
             .NotEmpty()
             .MaximumLength(100);

        RuleFor(x => x.Address)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Capacity)
            .GreaterThan(0)
            .WithMessage("Venue capacity must be greater than zero.");
    }
    public void AddCustomValidationRules()
    {
        RuleFor(x => x)
    .MustAsync(async (venue, cancellationToken) =>
    {
        var existingVenues = await _unitOfWork.Venues.ExistsByNameAndAddressAsync(
            venue.Name,
            venue.Address,
            cancellationToken);

        return !existingVenues;
    })
    .WithMessage("A venue with the same name and address already exists.");
    }
}