using AutoMapper;
using Evently.Application.Features.Events.DTOs;
using Evently.Domain.Entities;

namespace Evently.Application.Mappings.EventMapping;

public class EventListMappingProfile : Profile
{
    public EventListMappingProfile()
    {
        CreateMap<Event, EventListResponse>()
            .ForMember(
                dest => dest.Status,
                opt => opt.MapFrom(src => src.Status.ToString())
            );
    }
}