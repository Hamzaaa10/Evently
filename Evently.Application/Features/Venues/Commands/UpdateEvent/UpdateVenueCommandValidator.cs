using Evently.Application.Abstractions.Persistence;
using Evently.Application.Features.Venues.Commands.UpdateVenue;
using FluentValidation;

namespace Evently.Application.Features.Venues.Commands.CreateVenue;

public class UpdateVenueCommandValidator
    : AbstractValidator<UpdateVenueCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    public UpdateVenueCommandValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        AddBasicValidationRules();
        AddCustomValidationRules();
    }
    public void AddBasicValidationRules()
    {
        RuleFor(x => x.Id)
           .GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Address)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Capacity)
            .GreaterThan(0);


    }
    public void AddCustomValidationRules()
    {
        RuleFor(x => x)
            .MustAsync(async (venue, cancellationToken) =>
            {
                return !await _unitOfWork.Venues
                    .ExistsByNameAndAddressAsync(
                        venue.Name,
                        venue.Address,
                        cancellationToken,
                        venue.Id);
            })
            .WithMessage("A venue with the same name and address already exists.");
    }
}