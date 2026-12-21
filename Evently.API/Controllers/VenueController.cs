using Evently.Application.Features.Venues.Commands.CreateVenue;
using Evently.Application.Features.Venues.Query.GetVenueById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Evently.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VenueController : ControllerBase
    {
        private readonly ISender _sender
            ;
        public VenueController(ISender sender)
        {
            _sender = sender;
        }
        [HttpPost]
        public async Task<IActionResult> CreateVenue(CreateVenueCommand command)
        {
            var venueId = await _sender.Send(command);
            return CreatedAtAction(
                        nameof(GetVenueById),
                        new { id = venueId },
                        new { id = venueId });
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetVenueById(
    [FromRoute] int id,
    CancellationToken cancellationToken)
        {
            var query = new GetVenueByIdQuery(id);

            var venue = await _sender.Send(query, cancellationToken);

            if (venue is null)
                return NotFound();

            return Ok(venue);
        }
    }
}
