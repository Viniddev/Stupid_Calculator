using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RabbitMQ.AMQP.Client;
using System.Text.Json;
using WebSocket.Application.Contratos;
using WebSocket.Application.Interfaces.Mediator;
using WebSocket.Application.Mediator;
using WebSocket.Application.UseCases.ProcessarCalculo;
using WebSocket.Infrastructure.Interfaces;

namespace WebSocket.Infrastructure.Mensageria;

public class ProcessadorDeCalculoSolicitado(
    IServiceScopeFactory fabricaDeEscopos,
    ILogger<ProcessadorDeCalculoSolicitado> logger) : IProcessadorDeMensagem
{
    public const int TamanhoMaximoDaMensagem = 4 * 1024;

    public async Task ProcessarAsync(IContext contexto, IMessage mensagem, CancellationToken cancellationToken)
    {
        var solicitado = Ler(mensagem.Body());

        if (solicitado is null)
        {
            contexto.Discard();
            return;
        }

        // O mediator é registrado por escopo e o consumidor vive como singleton: um escopo por mensagem.
        await using var escopo = fabricaDeEscopos.CreateAsyncScope();
        var mediador = escopo.ServiceProvider.GetRequiredService<IMediator>();

        try
        {
            await mediador.Send(
                new ProcessarCalculoCommand(
                    solicitado.CalculoId,
                    solicitado.PrimeiraParcela,
                    solicitado.SegundaParcela,
                    solicitado.SolicitadoEm,
                    solicitado.EnfileiradoEm),
                cancellationToken);
            contexto.Accept();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            contexto.Requeue();
        }
        catch (ValidacaoException)
        {
            logger.LogWarning("Mensagem inválida descartada.");
            contexto.Discard();
        }
        catch (Exception excecao)
        {
            logger.LogError(excecao, "Erro inesperado no cálculo {CalculoId}; mensagem descartada.", solicitado.CalculoId);
            contexto.Discard();
        }
    }

    private CalculoSolicitado? Ler(byte[]? corpo)
    {
        if (corpo is null || corpo.Length is 0 or > TamanhoMaximoDaMensagem)
        {
            logger.LogWarning("Mensagem vazia ou grande demais descartada.");
            return null;
        }

        try
        {
            var solicitado = JsonSerializer.Deserialize<CalculoSolicitado>(corpo, JsonSerializerOptions.Web);

            if (solicitado is null)
            {
                logger.LogWarning("Mensagem ilegível descartada.");
            }

            return solicitado;
        }
        catch (JsonException)
        {
            logger.LogWarning("Mensagem ilegível descartada.");
            return null;
        }
    }
}
