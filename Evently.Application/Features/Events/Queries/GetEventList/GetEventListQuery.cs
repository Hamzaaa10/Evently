using Evently.Application.Common.Models;
using Evently.Application.Features.Events.DTOs;
using MediatR;

public record GetEventListQuery(
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<PaginatedList<EventListResponse>?>;