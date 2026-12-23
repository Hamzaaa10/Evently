namespace Evently.Application.Features.VenueSections.DTOs;

public record VenueSectionResponse(
    int Id,
    string Name,
    int Capacity,
    int VenueId
);