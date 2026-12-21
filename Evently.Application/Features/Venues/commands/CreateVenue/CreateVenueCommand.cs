using MediatR;

namespace Evently.Application.Features.Venues.Commands.CreateVenue;

public record CreateVenueCommand(
    string Name,
    string Address,
    int Capacity
) : IRequest<int>;