using NSubstitute;
using WebSocket.Domain.Entities;
using WebSocket.Domain.ValueObjects;
using WebSocket.Infrastructure.Armazenamento;

namespace WebSocket.Tests.Infrastructure.Armazenamento;

public class ArmazenamentoDeCalculosEmMemoriaTests
{
    private static readonly DateTimeOffset Inicio = new(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid CalculoId = Guid.Parse("3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11");

    private readonly TimeProvider _relogio = Substitute.For<TimeProvider>();
    private readonly ArmazenamentoDeCalculosEmMemoria _armazenamento;
    private DateTimeOffset _agora = Inicio;

    public ArmazenamentoDeCalculosEmMemoriaTests()
    {
        _relogio.GetUtcNow().Returns(_ => _agora);
        _armazenamento = new ArmazenamentoDeCalculosEmMemoria(_relogio);
    }

    private static RegistroDeStatus Registro(StatusDoCalculo status) => new(status, Inicio, null, null);

    [Fact]
    public void ObterHistorico_DeveDevolverOsRegistrosNaOrdemEmQueChegaram()
    {
        _armazenamento.Registrar(CalculoId, Registro(StatusDoCalculo.Requested));
        _armazenamento.Registrar(CalculoId, Registro(StatusDoCalculo.Queued));

        Assert.Equal(
            [Registro(StatusDoCalculo.Requested), Registro(StatusDoCalculo.Queued)],
            _armazenamento.ObterHistorico(CalculoId));
    }

    [Fact]
    public void ObterHistorico_DeveDevolverListaVazia_QuandoOCalculoNaoExistir()
    {
        Assert.Empty(_armazenamento.ObterHistorico(CalculoId));
    }

    [Fact]
    public void Registrar_DeveIgnorarStatusRepetido_QuandoAFilaReentregarAMensagem()
    {
        _armazenamento.Registrar(CalculoId, Registro(StatusDoCalculo.Processing));
        _armazenamento.Registrar(CalculoId, Registro(StatusDoCalculo.Processing));

        Assert.Single(_armazenamento.ObterHistorico(CalculoId));
    }

    [Fact]
    public void ObterHistorico_DeveManterOCalculo_AteUmInstanteAntesDaValidade()
    {
        _armazenamento.Registrar(CalculoId, Registro(StatusDoCalculo.Requested));

        _agora = Inicio + ArmazenamentoDeCalculosEmMemoria.Validade - TimeSpan.FromSeconds(1);

        Assert.Single(_armazenamento.ObterHistorico(CalculoId));
    }

    [Fact]
    public void ObterHistorico_DeveEsquecerOCalculo_QuandoAValidadeVencer()
    {
        _armazenamento.Registrar(CalculoId, Registro(StatusDoCalculo.Requested));

        _agora = Inicio + ArmazenamentoDeCalculosEmMemoria.Validade;

        Assert.Empty(_armazenamento.ObterHistorico(CalculoId));
    }

    [Fact]
    public void Registrar_DeveRemoverOMaisAntigo_QuandoOLimiteForAtingido()
    {
        var maisAntigo = Guid.NewGuid();
        _armazenamento.Registrar(maisAntigo, Registro(StatusDoCalculo.Requested));
        for (var indice = 1; indice < ArmazenamentoDeCalculosEmMemoria.LimiteDeCalculos; indice++)
        {
            _agora = Inicio.AddMilliseconds(indice);
            _armazenamento.Registrar(Guid.NewGuid(), Registro(StatusDoCalculo.Requested));
        }

        _armazenamento.Registrar(CalculoId, Registro(StatusDoCalculo.Requested));

        Assert.Empty(_armazenamento.ObterHistorico(maisAntigo));
        Assert.Single(_armazenamento.ObterHistorico(CalculoId));
    }
}
