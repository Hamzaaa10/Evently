using Evently.Application.Abstractions.Persistence;
using FluentValidation;

namespace Evently.Application.Features.VenueSections.Commands.CreateVenueSection;

public class CreateVenueSectionCommandValidator
    : AbstractValidator<CreateVenueSectionCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateVenueSectionCommandValidator(IUnitOfWork unitOfWork)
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

        RuleFor(x => x.Capacity)
            .GreaterThan(0);

    }
    public void AddCustomValidationRules()
    {
        RuleFor(x => x.VenueId)
                    .GreaterThan(0)
                    .MustAsync(async (venueId, cancellationToken) =>
                    {
                        var venue = await _unitOfWork.Venues.GetByIdAsync(
                            venueId,
                            cancellationToken);

                        return venue is not null;
                    })
                    .WithMessage("The selected venue does not exist.");

        RuleFor(x => x)
            .MustAsync(async (command, cancellationToken) =>
            {
                return !await _unitOfWork.VenueSections.ExistsByNameAsync(
                    command.VenueId,
                    command.Name,
                    cancellationToken);
            })
            .WithMessage("A section with the same name already exists in this venue.");
    }


}