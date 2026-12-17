using Evently.Application.Features.Events.Commands.CreateEvent;
using Evently.Application.Features.Events.Queries.GetEventById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Evently.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly ISender _sender;

    public EventsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateEvent(
        CreateEventCommand command,
        CancellationToken cancellationToken)
    {
        var eventId = await _sender.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetEventById),
            new { id = eventId },
            new { id = eventId });
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetEventById(
        int id, CancellationToken cancellationToken)
    {
        var query = new GetEventByIdQuery(id);
        var eventResponse = await _sender.Send(query, cancellationToken);

        if (eventResponse is null)
            return NotFound();

        return Ok(eventResponse);
    }
    [HttpGet]
    public async Task<IActionResult> GetEventList(

        CancellationToken cancellationToken)
    {
        var query = new GetEventListQuery(1, 10);
        var eventList = await _sender.Send(query, cancellationToken);
        return Ok(eventList);
    }
}