using AutoMapper;
using Evently.Application.Abstractions.Persistence;
using MediatR;

namespace Evently.Application.Features.Venues.Commands.UpdateVenue;

public class UpdateVenueCommandHandler
    : IRequestHandler<UpdateVenueCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateVenueCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<bool> Handle(
        UpdateVenueCommand request,
        CancellationToken cancellationToken)
    {
        var venue = await _unitOfWork.Venues.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (venue is null)
            return false;

        _mapper.Map(request, venue);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}