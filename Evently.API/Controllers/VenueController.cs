using Evently.Application.Features.Venues.Commands.CreateVenue;
using Evently.Application.Features.Venues.Commands.DeleteVenue;
using Evently.Application.Features.Venues.Commands.UpdateVenue;
using Evently.Application.Features.Venues.Queries.GetVenues;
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
        [HttpGet]
        public async Task<IActionResult> GetVenues(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    CancellationToken cancellationToken = default)
        {
            var query = new GetVenuesQuery(pageNumber, pageSize);

            var venues = await _sender.Send(query, cancellationToken);

            return Ok(venues);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateVenue(
    int id,
    UpdateVenueCommand command,
    CancellationToken cancellationToken)
        {

            var result = await _sender.Send(command, cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteVenue(
    int id,
    CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new DeleteVenueCommand(id),
                cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
