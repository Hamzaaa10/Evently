using AutoMapper;
using Evently.Application.Features.Venues.Commands.UpdateVenue;
using Evently.Domain.Entities;

namespace Evently.Application.Mappings.VenuesMapping.CommandMapping;

public class UpdateVenueMappingProfile : Profile
{
    public UpdateVenueMappingProfile()
    {
        CreateMap<UpdateVenueCommand, Venue>()
     .ForMember(dest => dest.Id, opt => opt.Ignore())
     .ForMember(dest => dest.Sections, opt => opt.Ignore())
     .ForMember(dest => dest.Events, opt => opt.Ignore());
    }
}