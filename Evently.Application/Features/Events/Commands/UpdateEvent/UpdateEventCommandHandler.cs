using AutoMapper;
using Evently.Application.Abstractions.Persistence;
using MediatR;

namespace Evently.Application.Features.Events.Commands.UpdateEvent;

public class UpdateEventCommandHandler
    : IRequestHandler<UpdateEventCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateEventCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<bool> Handle(
        UpdateEventCommand request,
        CancellationToken cancellationToken)
    {
        var eventEntity = await _unitOfWork.Events.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (eventEntity is null)
            return false;

        _mapper.Map(request, eventEntity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}