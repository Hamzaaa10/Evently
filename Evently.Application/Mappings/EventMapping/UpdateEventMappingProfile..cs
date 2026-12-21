using AutoMapper;
using Evently.Domain.Entities;

namespace Evently.Application.Mappings.EventMapping
{
    public class UpdateEventCommandMapping : Profile
    {
        public UpdateEventCommandMapping()
        {
            CreateMap<UpdateEventCommand, Event>()
     .ForMember(dest => dest.Id, opt => opt.Ignore())
     .ForMember(dest => dest.Status, opt => opt.Ignore())
     .ForMember(dest => dest.OrganizerId, opt => opt.Ignore())
     .ForMember(dest => dest.Venue, opt => opt.Ignore())
     .ForMember(dest => dest.TicketTypes, opt => opt.Ignore())
     .ForMember(dest => dest.EventSeats, opt => opt.Ignore());
        }
    }
}
