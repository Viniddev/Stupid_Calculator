using Enqueue.Application.Interfaces.Mediator;
using Enqueue.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Enqueue.Application.Mediator;

public class ExecutorDeEvento<TEvento> : IExecutorDeEvento
    where TEvento : IEventoDeDominio
{
    public async Task Executar(
        IEventoDeDominio evento,
        IServiceProvider provedor,
        CancellationToken cancellationToken)
    {
        foreach (var handler in provedor.GetServices<INotificationHandler<TEvento>>())
        {
            await handler.Handle((TEvento)evento, cancellationToken);
        }
    }
}