using Enqueue.Domain.ViewModel.Request;
using Enqueue.Infrastructure.Interfaces;
using Microsoft.Extensions.Options;
using RabbitMQ.AMQP.Client;
using RabbitMQ.AMQP.Client.Impl;
using System.Diagnostics.CodeAnalysis;

namespace Enqueue.Infrastructure.Mensageria;

[ExcludeFromCodeCoverage(Justification = "Só funciona contra o broker real, e teste unitário não usa RabbitMQ.")]
public sealed class ProvedorDoPublicadorAmqp(
    IOptions<OpcoesDoRabbitMq> opcoes
) : IProvedorDoPublicadorAmqp, IAsyncDisposable
{
    #region propertys
    private const string FilaPrincipal = "calculos.solicitados";
    private const string ExchangeDeMortas = "calculos.dlx";
    private const string FilaDeMortas = "calculos.solicitados.mortos";

    private readonly SemaphoreSlim _trava = new(1, 1);
    private IEnvironment? _ambiente;
    private IPublisher? _publisher;
    #endregion

    public async Task<IPublisher> ObterAsync(CancellationToken cancellationToken)
    {
        if (_publisher is { State: not State.Closed })
        {
            return _publisher;
        }

        await _trava.WaitAsync(cancellationToken);
        try
        {
            if (_publisher is { State: not State.Closed })
            {
                return _publisher;
            }

            // Publisher fechado significa que a reconexão automática da biblioteca desistiu: recomeça do zero.
            await FecharAsync();
            return await ConectarAsync(cancellationToken);
        }
        finally
        {
            _trava.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await FecharAsync();
        _trava.Dispose();
    }

    private async Task<IPublisher> ConectarAsync(CancellationToken cancellationToken)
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
            var conexao = await ambiente.CreateConnectionAsync(cancellationToken);
            await DeclararTopologiaAsync(conexao.Management());
            var publisher = await conexao.PublisherBuilder().Queue(FilaPrincipal).BuildAsync(cancellationToken);

            (_ambiente, _publisher) = (ambiente, publisher);
            return publisher;
        }
        catch
        {
            await ambiente.CloseAsync();
            throw;
        }
    }

    private static async Task DeclararTopologiaAsync(IManagement management)
    {
        await management.Exchange(ExchangeDeMortas).Type(ExchangeType.FANOUT).DeclareAsync();
        await management.Queue(FilaDeMortas).Type(QueueType.QUORUM).DeclareAsync();
        await management.Binding().SourceExchange(ExchangeDeMortas).DestinationQueue(FilaDeMortas).BindAsync();
        await management.Queue(FilaPrincipal).Type(QueueType.QUORUM).DeadLetterExchange(ExchangeDeMortas).DeclareAsync();
    }

    private async Task FecharAsync()
    {
        if (_ambiente is not null)
        {
            await _ambiente.CloseAsync();
        }

        (_ambiente, _publisher) = (null, null);
    }
}
