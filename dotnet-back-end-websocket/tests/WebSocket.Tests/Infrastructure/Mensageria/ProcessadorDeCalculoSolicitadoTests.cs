using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using RabbitMQ.AMQP.Client;
using System.Text;
using WebSocket.Application.Interfaces.Mediator;
using WebSocket.Application.Mediator;
using WebSocket.Application.UseCases.ProcessarCalculo;
using WebSocket.Domain.Entities;
using WebSocket.Infrastructure.Mensageria;

namespace WebSocket.Tests.Infrastructure.Mensageria;

public class ProcessadorDeCalculoSolicitadoTests
{
    private const string MensagemValida = """
        {"calculoId":"3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11","primeiraParcela":2,"segundaParcela":3,
         "solicitadoEm":"2026-12-07T12:00:00Z","enfileiradoEm":"2026-12-07T12:00:00.010Z"}
        """;

    private readonly IMediator _mediador = Substitute.For<IMediator>();
    private readonly IContext _contexto = Substitute.For<IContext>();
    private readonly ProcessadorDeCalculoSolicitado _processador;

    public ProcessadorDeCalculoSolicitadoTests()
    {
        var provedor = new ServiceCollection().AddScoped(_ => _mediador).BuildServiceProvider();
        _processador = new ProcessadorDeCalculoSolicitado(
            provedor.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<ProcessadorDeCalculoSolicitado>.Instance);
    }

    private static IMessage Mensagem(string? corpo)
    {
        var mensagem = Substitute.For<IMessage>();
        mensagem.Body().Returns(corpo is null ? null! : Encoding.UTF8.GetBytes(corpo));

        return mensagem;
    }

    private Task Processar(string? corpo, CancellationToken cancellationToken = default) =>
        _processador.ProcessarAsync(_contexto, Mensagem(corpo), cancellationToken);

    private void MediadorLanca(Exception excecao) =>
        _mediador.Send(Arg.Any<ProcessarCalculoCommand>(), Arg.Any<CancellationToken>()).ThrowsAsync(excecao);

    [Fact]
    public async Task ProcessarAsync_DeveEnviarOComandoEAceitar_QuandoAMensagemForValida()
    {
        await Processar(MensagemValida);

        await _mediador.Received(1).Send(
            new ProcessarCalculoCommand(
                Guid.Parse("3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11"),
                2,
                3,
                new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero),
                new DateTimeOffset(2026, 12, 7, 12, 0, 0, 10, TimeSpan.Zero)),
            Arg.Any<CancellationToken>());
        _contexto.Received(1).Accept();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("isto não é json")]
    [InlineData("null")]
    [InlineData("""{"primeiraParcela":1.5}""")]
    [InlineData("""{"primeiraParcela":2147483648}""")]
    public async Task ProcessarAsync_DeveDescartarSemProcessar_QuandoAMensagemForIlegivel(string? corpo)
    {
        await Processar(corpo);

        await _mediador.DidNotReceiveWithAnyArgs().Send(Arg.Any<ProcessarCalculoCommand>(), default);
        _contexto.Received(1).Discard();
    }

    [Fact]
    public async Task ProcessarAsync_DeveDescartarSemProcessar_QuandoAMensagemPassarDoTamanhoMaximo()
    {
        var corpo = new string(' ', ProcessadorDeCalculoSolicitado.TamanhoMaximoDaMensagem + 1);

        await Processar(corpo);

        await _mediador.DidNotReceiveWithAnyArgs().Send(Arg.Any<ProcessarCalculoCommand>(), default);
        _contexto.Received(1).Discard();
    }

    [Fact]
    public async Task ProcessarAsync_DeveDescartar_QuandoAValidacaoRecusarAMensagem()
    {
        MediadorLanca(new ValidacaoException(["Informe a segunda parcela."]));

        await Processar(MensagemValida);

        _contexto.Received(1).Discard();
        _contexto.DidNotReceive().Accept();
    }

    [Fact]
    public async Task ProcessarAsync_DeveDescartarSemReenfileirar_QuandoHouverErroInesperado()
    {
        MediadorLanca(new InvalidOperationException("falha"));

        await Processar(MensagemValida);

        _contexto.Received(1).Discard();
        _contexto.DidNotReceive().Requeue();
    }

    [Fact]
    public async Task ProcessarAsync_DeveDevolverParaAFila_QuandoAApiEstiverDesligando()
    {
        using var desligamento = new CancellationTokenSource();
        await desligamento.CancelAsync();
        MediadorLanca(new OperationCanceledException());

        await Processar(MensagemValida, desligamento.Token);

        _contexto.Received(1).Requeue();
        _contexto.DidNotReceive().Accept();
    }

    [Fact]
    public async Task ProcessarAsync_DeveAceitar_QuandoOCalculoTerminarEmFailedPorEstouro()
    {
        _mediador
            .Send(Arg.Any<ProcessarCalculoCommand>(), Arg.Any<CancellationToken>())
            .Returns(StatusDoCalculo.Failed);

        await Processar(MensagemValida);

        _contexto.Received(1).Accept();
    }
}
