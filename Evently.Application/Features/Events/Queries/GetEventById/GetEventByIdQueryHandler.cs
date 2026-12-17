using AutoMapper;
using Evently.Application.Abstractions.Persistence;
using Evently.Application.Features.Events.DTOs;
using MediatR;


namespace Evently.Application.Features.Events.Queries.GetEventById
{
    public class GetEventListQueryHandler
    : IRequestHandler<GetEventByIdQuery, EventResponse?>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public GetEventListQueryHandler(
            IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<EventResponse?> Handle(
            GetEventByIdQuery request,
            CancellationToken cancellationToken)
        {
            var eventEntity = await _unitOfWork.Events.GetByIdAsync(
                request.Id,
                cancellationToken);

            if (eventEntity is null)
                return null;

            return _mapper.Map<EventResponse>(eventEntity);
        }
    }
}