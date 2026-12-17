using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Application.Features.Events.Commands.CreateEvent
{
    public record CreateEventCommand(
    string Name,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    int VenueId,
    int OrganizerId
);
}
