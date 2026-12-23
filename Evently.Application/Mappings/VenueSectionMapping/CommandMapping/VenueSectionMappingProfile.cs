using AutoMapper;
using Evently.Application.Features.VenueSections.Commands.CreateVenueSection;
using Evently.Domain.Entities;

namespace Evently.Application.Mappings.VenueSectionMapping.Command
{
    public class VenueSectionMappingProfile : Profile
    {
        public VenueSectionMappingProfile()
        {
            CreateMap<CreateVenueSectionCommand, VenueSection>();
        }
    }
}
