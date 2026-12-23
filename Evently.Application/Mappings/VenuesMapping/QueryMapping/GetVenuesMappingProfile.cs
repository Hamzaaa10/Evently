using AutoMapper;
using Evently.Application.Features.Venues.DTOs;
using Evently.Domain.Entities;

namespace Evently.Application.Mappings.VenuesMapping.CommandMapping.QueryMapping;

public class GetVenueByIdMappingProfile : Profile
{
    public GetVenueByIdMappingProfile()
    {
        CreateMap<Venue, VenueListResponse>();
    }
}

