using Evently.Application.Features.VenueSections.DTOs;
using MediatR;

namespace Evently.Application.Features.VenueSections.Queries.GetVenueSectionById;

public record GetVenueSectionByIdQuery(int Id)
    : IRequest<VenueSectionResponse?>;