using Evently.Domain.Enums;
using MediatR;

public record UpdateEventCommand(
    string Name,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    EventType Type,
    int VenueId
) : IRequest<bool>
{
    public int Id { get; init; }
}