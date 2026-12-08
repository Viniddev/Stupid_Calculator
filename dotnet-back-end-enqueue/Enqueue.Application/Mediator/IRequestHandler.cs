namespace Enqueue.Application.Mediator;

public interface IRequestHandler<in TRequest, TResposta>
    where TRequest : IRequest<TResposta>
{
    Task<TResposta> Handle(TRequest request, CancellationToken cancellationToken);
}