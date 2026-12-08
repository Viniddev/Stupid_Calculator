using WebSocket.Domain.Interfaces;

namespace WebSocket.Application.Interfaces.Mediator;

public interface INotificationHandler<in TEvento>
    where TEvento : IEventoDeDominio
{
    Task Handle(TEvento evento, CancellationToken cancellationToken);
}