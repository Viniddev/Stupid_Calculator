using RabbitMQ.AMQP.Client;

namespace WebSocket.Infrastructure.Interfaces;

public interface IProcessadorDeMensagem
{
    Task ProcessarAsync(IContext contexto, IMessage mensagem, CancellationToken cancellationToken);
}
