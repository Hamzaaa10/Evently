using AutoMapper;
using Evently.Application.Abstractions.Persistence;
using Evently.Application.Features.VenueSections.DTOs;
using MediatR;

namespace Evently.Application.Features.VenueSections.Queries.GetVenueSectionById;

public class GetVenueSectionByIdQueryHandler
    : IRequestHandler<GetVenueSectionByIdQuery, VenueSectionResponse?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetVenueSectionByIdQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<VenueSectionResponse?> Handle(
        GetVenueSectionByIdQuery request,
        CancellationToken cancellationToken)
    {
        var venueSection = await _unitOfWork.VenueSections.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (venueSection is null)
            return null;

        return _mapper.Map<VenueSectionResponse>(venueSection);
    }
}