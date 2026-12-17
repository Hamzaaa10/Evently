using Evently.Application.Features.Events.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Evently.Application.Features.Events.Queries.GetEventById;

    public record GetEventByIdQuery(int Id) : IRequest<EventResponse?>;
