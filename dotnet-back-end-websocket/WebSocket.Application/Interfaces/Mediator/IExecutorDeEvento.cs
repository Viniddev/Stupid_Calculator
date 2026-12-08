using WebHook.Domain.Interfaces;

namespace WebHook.Application.Interfaces.Mediator;

public interface IExecutorDeEvento
{
    Task Executar(IEventoDeDominio evento, IServiceProvider provedor, CancellationToken cancellationToken);
}