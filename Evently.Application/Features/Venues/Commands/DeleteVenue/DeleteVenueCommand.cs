using MediatR;

namespace Evently.Application.Features.Venues.Commands.DeleteVenue;

public record DeleteVenueCommand(int Id) : IRequest<bool>;