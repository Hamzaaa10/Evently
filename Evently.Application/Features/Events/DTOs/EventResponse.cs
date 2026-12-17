using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Application.Features.Events.DTOs;


    public record EventResponse(
        int Id,
        string Name,
        string Description,
        DateTime StartDate,
        DateTime EndDate,
        string Status,
        int VenueId
    );

