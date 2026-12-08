using Enqueue.Domain.Interfaces;

namespace Enqueue.Application.Interfaces.Mediator;

public interface IMediator
{
    Task<TResposta> Send<TResposta>(IRequest<TResposta> request, CancellationToken cancellationToken = default);

    Task Publish(IEventoDeDominio evento, CancellationToken cancellationToken = default);
}