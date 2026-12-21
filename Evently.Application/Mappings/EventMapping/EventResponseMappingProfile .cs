using AutoMapper;
using Evently.Application.Features.Events.DTOs;
using Evently.Domain.Entities;

namespace Evently.Application.Mappings.EventMapping;

public class EventResponseMappingProfile : Profile
{
    public EventResponseMappingProfile()
    {
        CreateMap<Event, EventResponse>()
            .ForMember(
                dest => dest.Status,
                opt => opt.MapFrom(src => src.Status.ToString())
            );
    }
}