using MediatR;

namespace Evently.Application.Features.Events.Commands.DeleteEvent
{
    public record DeleteEventCommand(int id) : IRequest<bool>;

}
