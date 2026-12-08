using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.AMQP.Client;
using RabbitMQ.AMQP.Client.Impl;
using System.Diagnostics.CodeAnalysis;
using WebSocket.Domain.ViewModel.Request;
using WebSocket.Infrastructure.Interfaces;

namespace WebSocket.Infrastructure.Mensageria;

[ExcludeFromCodeCoverage(Justification = "Só funciona contra o broker real, e teste unitário não usa RabbitMQ.")]
public sealed class ConsumidorDeCalculoSolicitado(
    IOptions<OpcoesDoRabbitMq> opcoes,
    IProcessadorDeMensagem processador,
    ILogger<ConsumidorDeCalculoSolicitado> logger) : BackgroundService
{
    private static readonly TimeSpan PrimeiraEspera = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan EsperaMaxima = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var configuracao = opcoes.Value;
        var ambiente = AmqpEnvironment.Create(
            ConnectionSettingsBuilder.Create()
                .Host(configuracao.Host)
                .Port(configuracao.Porta)
                .User(configuracao.Usuario)
                .Password(configuracao.Senha)
                .Build());

        try
        {
            var conexao = await ConectarAsync(ambiente, stoppingToken);
            await DeclararTopologiaAsync(conexao.Management());

            // Crédito 1 equivale ao prefetch 1: uma mensagem por vez, liquidada só depois do processamento.
            using var consumidor = await conexao.ConsumerBuilder()
                .Queue(TopologiaDoRabbitMq.FilaPrincipal)
                .InitialCredits(1)
                .MessageHandler((contexto, mensagem) => processador.ProcessarAsync(contexto, mensagem, stoppingToken))
                .BuildAndStartAsync(stoppingToken);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        finally
        {
            await ambiente.CloseAsync();
        }
    }

    private async Task<IConnection> ConectarAsync(IEnvironment ambiente, CancellationToken stoppingToken)
    {
        var espera = PrimeiraEspera;

        while (true)
        {
            try
            {
                return await ambiente.CreateConnectionAsync(stoppingToken);
            }
            catch (Exception excecao) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(excecao, "RabbitMQ indisponível; nova tentativa em {Espera}.", espera);
                await Task.Delay(espera, stoppingToken);
                espera = espera * 2 > EsperaMaxima ? EsperaMaxima : espera * 2;
            }
        }
    }

    private static async Task DeclararTopologiaAsync(IManagement management)
    {
        await management.Exchange(TopologiaDoRabbitMq.ExchangeDeMortas).Type(ExchangeType.FANOUT).DeclareAsync();
        await management.Queue(TopologiaDoRabbitMq.FilaDeMortas).Type(QueueType.QUORUM).DeclareAsync();
        await management.Binding()
            .SourceExchange(TopologiaDoRabbitMq.ExchangeDeMortas)
            .DestinationQueue(TopologiaDoRabbitMq.FilaDeMortas)
            .BindAsync();
        await management.Queue(TopologiaDoRabbitMq.FilaPrincipal)
            .Type(QueueType.QUORUM)
            .DeadLetterExchange(TopologiaDoRabbitMq.ExchangeDeMortas)
            .DeclareAsync();
    }
}
