
using AutoMapper;
using Evently.Application.Abstractions.Persistence;
using Evently.Domain.Entities;
using MediatR;

namespace Evently.Application.Features.Events.Commands.CreateEvent;

public class CreateEventCommandHandler
    : IRequestHandler<CreateEventCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateEventCommandHandler(
      
        IUnitOfWork unitOfWork ,
         IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<int> Handle(
        CreateEventCommand request,
        CancellationToken cancellationToken)
    {
        var venue = await _unitOfWork.Venues.GetByIdAsync(
            request.VenueId,
            cancellationToken);

        if (venue is null)
            throw new KeyNotFoundException("Venue not found.");

        var newEvent = _mapper.Map<Event>(request);

        await _unitOfWork.Events.AddAsync(newEvent, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return newEvent.Id;
    }
}
