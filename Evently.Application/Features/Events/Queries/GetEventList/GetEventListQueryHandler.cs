using AutoMapper;
using Evently.Application.Abstractions.Persistence;
using Evently.Application.Common.Models;
using Evently.Application.Features.Events.DTOs;
using MediatR;

namespace Evently.Application.Features.Events.Queries.GetEventList
{
    public class GetEventListQueryHandler : IRequestHandler<GetEventListQuery, PaginatedList<EventListResponse>?>
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public GetEventListQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<PaginatedList<EventListResponse>> Handle(
      GetEventListQuery request,
      CancellationToken cancellationToken)
        {
            var events = await _unitOfWork.Events.GetPaginatedAsync(
                request.PageNumber,
                request.PageSize,
                cancellationToken);

            var mappedEvents = _mapper.Map<List<EventListResponse>>(
                events.Items);

            return new PaginatedList<EventListResponse>(
                mappedEvents,
                events.TotalCount,
                events.PageNumber,
                events.PageSize);
        }
    }
}
