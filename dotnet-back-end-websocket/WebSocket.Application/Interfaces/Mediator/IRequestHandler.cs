namespace WebSocket.Application.Interfaces.Mediator;

public interface IRequestHandler<in TRequest, TResposta>
    where TRequest : IRequest<TResposta>
{
    Task<TResposta> Handle(TRequest request, CancellationToken cancellationToken);
}