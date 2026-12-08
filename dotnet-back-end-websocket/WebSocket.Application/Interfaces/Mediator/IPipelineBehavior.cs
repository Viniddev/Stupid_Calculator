using WebSocket.Application.Mediator;

namespace WebSocket.Application.Interfaces.Mediator;

public interface IPipelineBehavior<in TRequest, TResposta>
    where TRequest : IRequest<TResposta>
{
    Task<TResposta> Handle(
        TRequest request,
        RequestHandlerDelegate<TResposta> proximo,
        CancellationToken cancellationToken);
}