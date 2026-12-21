using Evently.Application.Features.Venues.DTOs;
using MediatR;

namespace Evently.Application.Features.Venues.Query.GetVenueById
{
    public record GetVenueByIdQuery(int Id) : IRequest<GetVenueByIdResponse?>;


}

