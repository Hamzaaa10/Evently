using Evently.Application.Common.Models;
using Evently.Application.Features.Venues.DTOs;
using MediatR;

namespace Evently.Application.Features.Venues.Queries.GetVenues;

public record GetVenuesQuery(
    int PageNumber,
    int PageSize
) : IRequest<PaginatedList<VenueListResponse>>;