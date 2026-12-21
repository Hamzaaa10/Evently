using Evently.Domain.Enums;
using MediatR;

namespace Evently.Application.Features.Events.Commands.CreateEvent;

public record CreateEventCommand(
    string Name,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    int VenueId,
        EventType Type

) : IRequest<int>;