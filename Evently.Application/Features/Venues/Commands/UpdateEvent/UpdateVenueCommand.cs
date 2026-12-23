using MediatR;

namespace Evently.Application.Features.Venues.Commands.UpdateVenue;

public record UpdateVenueCommand(
    string Name,
    string Address,
    int Capacity
) : IRequest<bool>
{
    public int Id { get; init; }
}