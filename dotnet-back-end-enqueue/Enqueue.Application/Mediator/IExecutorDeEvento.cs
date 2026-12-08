using Enqueue.Domain.Interfaces;

namespace Enqueue.Application.Mediator;

public interface IExecutorDeEvento
{
    Task Executar(IEventoDeDominio evento, IServiceProvider provedor, CancellationToken cancellationToken);
}