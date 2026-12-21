using AutoMapper;
using Evently.Application.Abstractions.Persistence;
using Evently.Application.Features.Venues.Commands.CreateVenue;
using Evently.Domain.Entities;
using MediatR;

namespace Evently.Application.Features.Venues.commands
{
    public class CreateVenueCommandHandler : IRequestHandler<CreateVenueCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateVenueCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<int> Handle(CreateVenueCommand request, CancellationToken cancellationToken)
        {
            var NewVenue = _mapper.Map<Venue>(request);
            await _unitOfWork.Venues.AddAsync(NewVenue, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return NewVenue.Id;
        }
    }
}
