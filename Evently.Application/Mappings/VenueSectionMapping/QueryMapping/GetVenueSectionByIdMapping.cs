using AutoMapper;
using Evently.Application.Features.VenueSections.DTOs;
using Evently.Domain.Entities;

namespace Evently.Application.Mappings.VenueSectionMapping.QueryMapping
{
    public class GetVenueSectionByIdMapping : Profile
    {
        public GetVenueSectionByIdMapping()
        {
            CreateMap<VenueSection, VenueSectionResponse>();
        }
    }
}
