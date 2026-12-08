using Enqueue.Domain.Interfaces;

namespace Enqueue.Application.Interfaces.Mediator;

public interface IExecutorDeEvento
{
    Task Executar(IEventoDeDominio evento, IServiceProvider provedor, CancellationToken cancellationToken);
}