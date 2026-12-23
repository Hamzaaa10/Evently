namespace Evently.Application.Features.Venues.DTOs;

public record VenueListResponse(
    int Id,
    string Name,
    string Address,
    int Capacity
);