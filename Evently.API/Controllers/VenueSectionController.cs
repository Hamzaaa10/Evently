using Evently.Application.Features.VenueSections.Commands.CreateVenueSection;
using Evently.Application.Features.VenueSections.Queries.GetVenueSectionById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Evently.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VenueSectionsController : ControllerBase
{
    private readonly ISender _sender;

    public VenueSectionsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateVenueSection(
        CreateVenueSectionCommand command,
        CancellationToken cancellationToken)
    {
        var sectionId = await _sender.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetVenueSectionById),
            new { id = sectionId },
            new { id = sectionId });
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetVenueSectionById(
    int id,
    CancellationToken cancellationToken)
    {
        var query = new GetVenueSectionByIdQuery(id);

        var venueSection = await _sender.Send(query, cancellationToken);

        if (venueSection is null)
            return NotFound();

        return Ok(venueSection);
    }
}