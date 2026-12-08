using WebSocket.Application.Interfaces.Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace WebSocket.Application.Mediator;

public class ExecutorDeRequest<TRequest, TResposta> : IExecutorDeRequest<TResposta>
    where TRequest : IRequest<TResposta>
{
    public Task<TResposta> Executar(
        IRequest<TResposta> request,
        IServiceProvider provedor,
        CancellationToken cancellationToken)
    {
        var requisicao = (TRequest)request;
        var handler = provedor.GetRequiredService<IRequestHandler<TRequest, TResposta>>();
        Task<TResposta> execucao() => handler.Handle(requisicao, cancellationToken);

        // Invertido para o primeiro behavior registrado ser o mais externo.
        var pipeline = provedor
            .GetServices<IPipelineBehavior<TRequest, TResposta>>()
            .Reverse()
            .Aggregate((RequestHandlerDelegate<TResposta>)execucao, (proximo, behavior) =>
                () => behavior.Handle(requisicao, proximo, cancellationToken));

        return pipeline();
    }
}