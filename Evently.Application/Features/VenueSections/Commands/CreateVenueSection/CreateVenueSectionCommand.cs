using MediatR;

namespace Evently.Application.Features.VenueSections.Commands.CreateVenueSection;

public record CreateVenueSectionCommand(
    string Name,
    int Capacity,
    int VenueId
) : IRequest<int>;