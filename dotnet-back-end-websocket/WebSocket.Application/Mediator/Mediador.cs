using WebSocket.Application.Interfaces.Mediator;
using WebSocket.Domain.Interfaces;

namespace WebSocket.Application.Mediator;

public class Mediador(IServiceProvider provedor) : IMediator
{
    public Task<TResposta> Send<TResposta>(IRequest<TResposta> request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var tipo = typeof(ExecutorDeRequest<,>).MakeGenericType(request.GetType(), typeof(TResposta));

        var executor = (IExecutorDeRequest<TResposta>)Activator.CreateInstance(tipo)!;

        return executor.Executar(request, provedor, cancellationToken);
    }

    public Task Publish(IEventoDeDominio evento, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(evento);

        var tipo = typeof(ExecutorDeEvento<>).MakeGenericType(evento.GetType());

        var executor = (IExecutorDeEvento)Activator.CreateInstance(tipo)!;

        return executor.Executar(evento, provedor, cancellationToken);
    }
}