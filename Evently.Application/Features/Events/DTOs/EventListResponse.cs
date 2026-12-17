namespace Evently.Application.Features.Events.DTOs;

public record EventListResponse(
    int Id,
    string Name,
    DateTime StartDate,
    DateTime EndDate,
    string Status,
    int VenueId
);