using Enqueue.Domain.Interfaces;

namespace Enqueue.Application.Mediator;

public interface INotificationHandler<in TEvento>
    where TEvento : IEventoDeDominio
{
    Task Handle(TEvento evento, CancellationToken cancellationToken);
}