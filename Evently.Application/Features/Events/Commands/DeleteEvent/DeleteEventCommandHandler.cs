using Evently.Application.Abstractions.Persistence;
using MediatR;

namespace Evently.Application.Features.Events.Commands.DeleteEvent
{
    public class DeleteEventCommandHandler : IRequestHandler<DeleteEventCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeleteEventCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<bool> Handle(DeleteEventCommand request, CancellationToken cancellationToken)
        {
            var eventEntity = await _unitOfWork.Events.GetByIdAsync(
            request.id,
            cancellationToken);

            if (eventEntity is null)
                return false;

            var hasBookings = await _unitOfWork.Events.HasBookingsAsync(
                request.id,
                cancellationToken);

            if (hasBookings)
                return false;

            _unitOfWork.Events.Delete(eventEntity);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}