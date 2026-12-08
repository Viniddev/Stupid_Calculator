namespace Enqueue.Application.Mediator;

public interface IExecutorDeRequest<TResposta>
{
    Task<TResposta> Executar(
        IRequest<TResposta> request,
        IServiceProvider provedor,
        CancellationToken cancellationToken);
}