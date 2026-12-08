using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using WebSocket.Application.UseCases.ProcessarCalculo;
using WebSocket.Domain.Entities;
using WebSocket.Domain.Eventos;
using WebSocket.Domain.ViewModel.Request;

namespace WebSocket.Tests.Application.UseCases;

public class ProcessarCalculoCommandHandlerTests
{
    private static readonly Guid CalculoId = Guid.Parse("3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11");
    private static readonly DateTimeOffset SolicitadoEm = new(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Agora = SolicitadoEm.AddSeconds(1);

    private readonly IPublicadorDeEventosDoCalculo _publicador = Substitute.For<IPublicadorDeEventosDoCalculo>();
    private readonly TimeProvider _relogio = Substitute.For<TimeProvider>();
    private readonly List<StatusDoCalculoAlterado> _publicados = [];
    private readonly ProcessarCalculoCommandHandler _handler;
    private int _chamadasQueFalham;

    public ProcessarCalculoCommandHandlerTests()
    {
        _relogio.GetUtcNow().Returns(Agora);
        _publicador
            .When(publicador => publicador.PublicarAsync(Arg.Any<Calculo>(), Arg.Any<CancellationToken>()))
            .Do(chamada =>
            {
                if (_chamadasQueFalham-- > 0)
                {
                    throw new InvalidOperationException("armazenamento indisponível");
                }

                _publicados.AddRange(chamada.Arg<Calculo>().RetirarEventos().Cast<StatusDoCalculoAlterado>());
            });

        _handler = new ProcessarCalculoCommandHandler(
            _publicador,
            _relogio,
            Options.Create(new OpcoesDoProcessamento { AtrasoDoProcessamento = TimeSpan.Zero }),
            NullLogger<ProcessarCalculoCommandHandler>.Instance);
    }

    private static ProcessarCalculoCommand Comando(int primeiraParcela = 6, int segundaParcela = 3) =>
        new(CalculoId, primeiraParcela, segundaParcela, SolicitadoEm, SolicitadoEm.AddMilliseconds(10));

    private IEnumerable<StatusDoCalculo> StatusPublicados() => _publicados.Select(evento => evento.Registro.Status);

    [Fact]
    public async Task Handle_DevePublicarTodosOsEstadosEmOrdem_QuandoASomaForCalculada()
    {
        var status = await _handler.Handle(Comando(6, 3), CancellationToken.None);

        Assert.Equal(StatusDoCalculo.Completed, status);
        Assert.Equal(
            [StatusDoCalculo.Requested, StatusDoCalculo.Queued, StatusDoCalculo.Processing, StatusDoCalculo.Completed],
            StatusPublicados());
        Assert.Equal(9, _publicados[^1].Registro.Soma);
    }

    [Fact]
    public async Task Handle_DeveTerminarEmFailed_QuandoASomaEstourarOInteiro()
    {
        var status = await _handler.Handle(Comando(int.MaxValue, 1), CancellationToken.None);

        Assert.Equal(StatusDoCalculo.Failed, status);
        Assert.Equal(MotivosDeFalha.SomaForaDoLimite, _publicados[^1].Registro.Motivo);
    }

    [Fact]
    public async Task Handle_DevePublicarFailedEPropagarOErro_QuandoHouverErroInesperado()
    {
        _chamadasQueFalham = 1;

        await Assert.ThrowsAsync<InvalidOperationException>(() => _handler.Handle(Comando(), CancellationToken.None));

        var falha = _publicados[^1].Registro;
        Assert.Equal((StatusDoCalculo.Failed, MotivosDeFalha.ErroInesperado), (falha.Status, falha.Motivo));
    }

    [Fact]
    public async Task Handle_DevePublicarAFilaAntesDaEsperaSemPublicarFailed_QuandoForCanceladoNaFila()
    {
        using var cancelamento = new CancellationTokenSource();
        await cancelamento.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _handler.Handle(Comando(), cancelamento.Token));

        Assert.Equal([StatusDoCalculo.Requested, StatusDoCalculo.Queued], StatusPublicados());
    }
}
