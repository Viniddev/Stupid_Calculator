using RabbitMQ.AMQP.Client;

namespace WebHook.Infrastructure.Interfaces;

public interface IProcessadorDeMensagem
{
    Task ProcessarAsync(IContext contexto, IMessage mensagem, CancellationToken cancellationToken);
}
