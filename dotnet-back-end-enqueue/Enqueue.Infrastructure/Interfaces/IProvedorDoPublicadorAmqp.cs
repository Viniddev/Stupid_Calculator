using RabbitMQ.AMQP.Client;

namespace Enqueue.Infrastructure.Interfaces;

public interface IProvedorDoPublicadorAmqp
{
    Task<IPublisher> ObterAsync(CancellationToken cancellationToken);
}
