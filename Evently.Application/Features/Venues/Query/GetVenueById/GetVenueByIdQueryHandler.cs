using AutoMapper;
using Evently.Application.Abstractions.Persistence;
using Evently.Application.Features.Venues.DTOs;
using Evently.Application.Features.Venues.Query.GetVenueById;
using MediatR;

namespace Evently.Application.Features.Venues.Queries.GetVenueById;

public class GetVenueByIdQueryHandler
    : IRequestHandler<GetVenueByIdQuery, GetVenueByIdResponse?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetVenueByIdQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<GetVenueByIdResponse?> Handle(
        GetVenueByIdQuery request,
        CancellationToken cancellationToken)
    {
        var venue = await _unitOfWork.Venues.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (venue is null)
            return null;

        return _mapper.Map<GetVenueByIdResponse>(venue);
    }


}