using AutoMapper;
using Evently.Application.Features.Events.Commands.CreateEvent;
using Evently.Domain.Entities;
using Evently.Domain.Enums;

namespace Evently.Application.Mappings.EventMapping;

public class EventMappingProfile : Profile
{
    public EventMappingProfile()
    {
        CreateMap<CreateEventCommand, Event>()
            .ForMember(
                dest => dest.Status,
                opt => opt.MapFrom(src => EventStatus.Draft)
            );
    }
}