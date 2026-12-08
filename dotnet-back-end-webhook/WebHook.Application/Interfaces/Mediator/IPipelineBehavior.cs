using WebHook.Application.Mediator;

namespace WebHook.Application.Interfaces.Mediator;

public interface IPipelineBehavior<in TRequest, TResposta>
    where TRequest : IRequest<TResposta>
{
    Task<TResposta> Handle(
        TRequest request,
        RequestHandlerDelegate<TResposta> proximo,
        CancellationToken cancellationToken);
}