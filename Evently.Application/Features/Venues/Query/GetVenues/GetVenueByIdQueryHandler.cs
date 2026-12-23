using AutoMapper;
using Evently.Application.Abstractions.Persistence;
using Evently.Application.Common.Models;
using Evently.Application.Features.Venues.DTOs;
using MediatR;

namespace Evently.Application.Features.Venues.Queries.GetVenues;

public class GetVenuesQueryHandler
    : IRequestHandler<GetVenuesQuery, PaginatedList<VenueListResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetVenuesQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PaginatedList<VenueListResponse>> Handle(
        GetVenuesQuery request,
        CancellationToken cancellationToken)
    {
        var venues = await _unitOfWork.Venues.GetPaginatedAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var mappedVenues = _mapper.Map<List<VenueListResponse>>(
            venues.Items);

        return new PaginatedList<VenueListResponse>(
            mappedVenues,
            venues.TotalCount,
            venues.PageNumber,
            venues.PageSize);
    }
}