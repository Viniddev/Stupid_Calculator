using Enqueue.Application.Contratos;
using Enqueue.Application.Interfaces;
using Enqueue.Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using RabbitMQ.AMQP.Client;
using RabbitMQ.AMQP.Client.Impl;
using System.Text.Json;

namespace Enqueue.Infrastructure.Mensageria;

public class PublicadorRabbitMq(IProvedorDoPublicadorAmqp provedor, ILogger<PublicadorRabbitMq> logger)
    : IPublicadorDeMensagem
{
    private static readonly TimeSpan TempoLimite = TimeSpan.FromSeconds(5);

    public async Task<bool> PublicarAsync(CalculoSolicitado mensagem, CancellationToken cancellationToken)
    {
        using var limite = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limite.CancelAfter(TempoLimite);

        try
        {
            var publisher = await provedor.ObterAsync(limite.Token);
            var corpo = JsonSerializer.SerializeToUtf8Bytes(mensagem, JsonSerializerOptions.Web);

            var resultado = await publisher.PublishAsync(new AmqpMessage(corpo), limite.Token);

            if (resultado.Outcome.State == OutcomeState.Accepted)
            {
                return true;
            }

            logger.LogWarning(
                "O broker não confirmou o cálculo {CalculoId}: {Estado}.",
                mensagem.CalculoId,
                resultado.Outcome.State);
            return false;
        }
        catch (Exception excecao) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(excecao, "Falha ao publicar o cálculo {CalculoId}.", mensagem.CalculoId);
            return false;
        }
    }
}
