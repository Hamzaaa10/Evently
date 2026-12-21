using AutoMapper;
using Evently.Application.Features.Venues.Commands.CreateVenue;
using Evently.Domain.Entities;

namespace Evently.Application.Mappings.VenuesMapping.CommandMapping;

public class CreateVenueMappingProfile : Profile
{
    public CreateVenueMappingProfile()
    {
        CreateMap<CreateVenueCommand, Venue>();
    }
}