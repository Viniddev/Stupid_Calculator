using Enqueue.Application.Contratos;
using Enqueue.Infrastructure.Interfaces;
using Enqueue.Infrastructure.Mensageria;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using RabbitMQ.AMQP.Client;
using System.Text;
using System.Text.Json;

namespace Enqueue.Tests.Infrastructure.Mensageria;

public class PublicadorRabbitMqTests
{
    private static readonly DateTimeOffset SolicitadoEm = new(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);

    private static readonly CalculoSolicitado Mensagem = new(
        Guid.Parse("3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11"),
        2,
        3,
        SolicitadoEm,
        SolicitadoEm.AddMilliseconds(10));

    private readonly IProvedorDoPublicadorAmqp _provedor = Substitute.For<IProvedorDoPublicadorAmqp>();
    private readonly IPublisher _publisher = Substitute.For<IPublisher>();
    private readonly PublicadorRabbitMq _publicador;

    public PublicadorRabbitMqTests()
    {
        _provedor.ObterAsync(Arg.Any<CancellationToken>()).Returns(_publisher);
        _publicador = new PublicadorRabbitMq(_provedor, NullLogger<PublicadorRabbitMq>.Instance);
    }

    private void BrokerResponde(OutcomeState estado)
    {
        _publisher
            .PublishAsync(Arg.Any<IMessage>(), Arg.Any<CancellationToken>())
            .Returns(chamada => new PublishResult(chamada.Arg<IMessage>(), new PublishOutcome(estado, null!, null!)));
    }

    [Fact]
    public async Task PublicarAsync_DeveDevolverTrue_QuandoOBrokerAceitar()
    {
        BrokerResponde(OutcomeState.Accepted);

        var confirmado = await _publicador.PublicarAsync(Mensagem, CancellationToken.None);

        Assert.True(confirmado);
    }

    [Theory]
    [InlineData(OutcomeState.Released)]
    [InlineData(OutcomeState.Rejected)]
    public async Task PublicarAsync_DeveDevolverFalse_QuandoOBrokerNaoAceitar(OutcomeState estado)
    {
        BrokerResponde(estado);

        var confirmado = await _publicador.PublicarAsync(Mensagem, CancellationToken.None);

        Assert.False(confirmado);
    }

    [Fact]
    public async Task PublicarAsync_DeveDevolverFalse_QuandoAPublicacaoFalhar()
    {
        _publisher
            .PublishAsync(Arg.Any<IMessage>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("conexão perdida"));

        var confirmado = await _publicador.PublicarAsync(Mensagem, CancellationToken.None);

        Assert.False(confirmado);
    }

    [Fact]
    public async Task PublicarAsync_DeveDevolverFalse_QuandoNaoConseguirConectar()
    {
        _provedor.ObterAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new InvalidOperationException("broker fora"));

        var confirmado = await _publicador.PublicarAsync(Mensagem, CancellationToken.None);

        Assert.False(confirmado);
    }

    [Fact]
    public async Task PublicarAsync_DeveDevolverFalse_QuandoOTempoLimiteEstourar()
    {
        _provedor.ObterAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new OperationCanceledException());

        var confirmado = await _publicador.PublicarAsync(Mensagem, CancellationToken.None);

        Assert.False(confirmado);
    }

    [Fact]
    public async Task PublicarAsync_DevePropagarOCancelamento_QuandoOClientCancelar()
    {
        using var cancelamento = new CancellationTokenSource();
        await cancelamento.CancelAsync();
        _provedor.ObterAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new OperationCanceledException());

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => _publicador.PublicarAsync(Mensagem, cancelamento.Token));
    }

    [Fact]
    public async Task PublicarAsync_DevePublicarOContratoEmJsonCamelCase()
    {
        BrokerResponde(OutcomeState.Accepted);

        await _publicador.PublicarAsync(Mensagem, CancellationToken.None);

        var publicada = (IMessage)_publisher.ReceivedCalls().Single().GetArguments()[0]!;
        var json = Encoding.UTF8.GetString(publicada.Body());
        Assert.Equal(Mensagem, JsonSerializer.Deserialize<CalculoSolicitado>(json, JsonSerializerOptions.Web));
        Assert.Contains("\"calculoId\":", json);
        Assert.Contains("\"primeiraParcela\":2", json);
        Assert.Contains("\"enfileiradoEm\":", json);
    }

    [Fact]
    public async Task PublicarAsync_DevePublicarMensagemDuravel()
    {
        BrokerResponde(OutcomeState.Accepted);

        await _publicador.PublicarAsync(Mensagem, CancellationToken.None);

        await _publisher.Received(1).PublishAsync(Arg.Is<IMessage>(m => m.Durable()), Arg.Any<CancellationToken>());
    }
}
