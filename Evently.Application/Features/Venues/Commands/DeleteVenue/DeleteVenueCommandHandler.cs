using Evently.Application.Abstractions.Persistence;
using MediatR;

namespace Evently.Application.Features.Venues.Commands.DeleteVenue;

public class DeleteVenueCommandHandler
    : IRequestHandler<DeleteVenueCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteVenueCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(
        DeleteVenueCommand request,
        CancellationToken cancellationToken)
    {
        var venue = await _unitOfWork.Venues.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (venue is null)
            return false;

        _unitOfWork.Venues.Delete(venue);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}