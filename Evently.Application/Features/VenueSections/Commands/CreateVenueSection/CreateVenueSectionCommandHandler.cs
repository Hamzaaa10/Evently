using AutoMapper;
using Evently.Application.Abstractions.Persistence;
using Evently.Domain.Entities;
using MediatR;

namespace Evently.Application.Features.VenueSections.Commands.CreateVenueSection;

public class CreateVenueSectionCommandHandler
    : IRequestHandler<CreateVenueSectionCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateVenueSectionCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<int> Handle(
        CreateVenueSectionCommand request,
        CancellationToken cancellationToken)
    {
        var venueSection = _mapper.Map<VenueSection>(request);

        await _unitOfWork.VenueSections.AddAsync(
            venueSection,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return venueSection.Id;
    }
}