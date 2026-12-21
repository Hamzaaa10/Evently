namespace Evently.Application.Features.Venues.DTOs
{
    public class GetVenueByIdResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int Capacity { get; set; }
    }
}
