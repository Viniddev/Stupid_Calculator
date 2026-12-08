using WebSocket.Domain.Interfaces;

namespace WebSocket.Application.Interfaces.Mediator;

public interface IExecutorDeEvento
{
    Task Executar(IEventoDeDominio evento, IServiceProvider provedor, CancellationToken cancellationToken);
}