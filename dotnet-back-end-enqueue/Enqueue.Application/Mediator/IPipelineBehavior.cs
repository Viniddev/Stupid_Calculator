namespace Enqueue.Application.Mediator;

public interface IPipelineBehavior<in TRequest, TResposta>
    where TRequest : IRequest<TResposta>
{
    Task<TResposta> Handle(
        TRequest request,
        RequestHandlerDelegate<TResposta> proximo,
        CancellationToken cancellationToken);
}