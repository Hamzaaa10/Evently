using Evently.Application.Abstractions.Persistence;
using FluentValidation;

namespace Evently.Application.Features.Events.Commands.UpdateEvent;

public class UpdateEventCommandValidator
    : AbstractValidator<UpdateEventCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    public UpdateEventCommandValidator(IUnitOfWork unitOfWork)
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

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(300);

        RuleFor(x => x.StartDate)
            .NotEmpty();

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate)
            .WithMessage("End date must be after start date.");

        RuleFor(x => x.Id)
     .GreaterThan(0);

        RuleFor(x => x.Type)
            .IsInEnum();

    }
    public void AddCustomValidationRules()
    {
        RuleFor(x => x.VenueId)
            .MustAsync(async (id, cancellationToken) =>
            {
                var venueEntity = await _unitOfWork.Venues.GetByIdAsync(id, cancellationToken);
                return venueEntity != null;
            })
            .WithMessage("venue with the specified ID does not exist.");
    }
}