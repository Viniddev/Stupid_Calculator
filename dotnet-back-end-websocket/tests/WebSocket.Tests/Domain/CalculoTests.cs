using WebSocket.Domain.Entities;
using WebSocket.Domain.Eventos;
using WebSocket.Domain.Exceptions;

namespace WebSocket.Tests.Domain;

public class CalculoTests
{
    private static readonly Guid CalculoId = Guid.Parse("3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11");
    private static readonly DateTimeOffset SolicitadoEm = new(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset EnfileiradoEm = SolicitadoEm.AddMilliseconds(10);
    private static readonly DateTimeOffset Agora = SolicitadoEm.AddSeconds(1);

    private static Calculo Receber(int primeiraParcela = 6, int segundaParcela = 3) =>
        Calculo.Receber(CalculoId, primeiraParcela, segundaParcela, SolicitadoEm, EnfileiradoEm);

    private static Calculo EmProcessamento(int primeiraParcela = 6, int segundaParcela = 3)
    {
        var calculo = Receber(primeiraParcela, segundaParcela);
        calculo.IniciarProcessamento(Agora);
        calculo.RetirarEventos();

        return calculo;
    }

    private static List<StatusDoCalculoAlterado> Eventos(Calculo calculo) =>
        calculo.RetirarEventos().Cast<StatusDoCalculoAlterado>().ToList();

    [Fact]
    public void Receber_DeveRegistrarRequestedEQueuedComOsHorariosDaMensagem()
    {
        var calculo = Receber();

        var eventos = Eventos(calculo);
        Assert.Equal(StatusDoCalculo.Queued, calculo.Status);
        Assert.Equal(
            [(StatusDoCalculo.Requested, SolicitadoEm), (StatusDoCalculo.Queued, EnfileiradoEm)],
            eventos.Select(evento => (evento.Registro.Status, evento.Registro.OcorridoEm)));
        Assert.All(eventos, evento => Assert.Equal(CalculoId, evento.CalculoId));
    }

    [Fact]
    public void IniciarProcessamento_DeveAvancarParaProcessing()
    {
        var calculo = Receber();
        calculo.RetirarEventos();

        calculo.IniciarProcessamento(Agora);

        var evento = Assert.Single(Eventos(calculo));
        Assert.Equal(StatusDoCalculo.Processing, calculo.Status);
        Assert.Equal((StatusDoCalculo.Processing, Agora), (evento.Registro.Status, evento.Registro.OcorridoEm));
    }

    [Fact]
    public void Somar_DeveConcluirComASoma()
    {
        var calculo = EmProcessamento(6, 3);

        calculo.Somar(Agora);

        var evento = Assert.Single(Eventos(calculo));
        Assert.Equal((StatusDoCalculo.Completed, 9), (calculo.Status, calculo.Soma));
        Assert.Equal(9, evento.Registro.Soma);
        Assert.Null(evento.Registro.Motivo);
        Assert.True(calculo.Encerrado);
    }

    [Theory]
    [InlineData(int.MaxValue, 0, int.MaxValue)]
    [InlineData(int.MinValue, 0, int.MinValue)]
    [InlineData(int.MaxValue, int.MinValue, -1)]
    public void Somar_DeveConcluir_QuandoASomaEstiverNoLimiteDoInteiro(int primeira, int segunda, int esperada)
    {
        var calculo = EmProcessamento(primeira, segunda);

        calculo.Somar(Agora);

        Assert.Equal((StatusDoCalculo.Completed, esperada), (calculo.Status, calculo.Soma));
    }

    [Theory]
    [InlineData(int.MaxValue, 1)]
    [InlineData(int.MinValue, -1)]
    public void Somar_DeveFalharComMotivoGenerico_QuandoASomaEstourarOInteiro(int primeira, int segunda)
    {
        var calculo = EmProcessamento(primeira, segunda);

        calculo.Somar(Agora);

        var evento = Assert.Single(Eventos(calculo));
        Assert.Equal(StatusDoCalculo.Failed, calculo.Status);
        Assert.Null(calculo.Soma);
        Assert.Equal(MotivosDeFalha.SomaForaDoLimite, evento.Registro.Motivo);
    }

    [Fact]
    public void Somar_DeveRecusar_QuandoOCalculoNaoEstiverEmProcessamento()
    {
        var calculo = Receber();

        Assert.Throws<TransicaoDeStatusInvalidaException>(() => calculo.Somar(Agora));
    }

    [Fact]
    public void IniciarProcessamento_DeveRecusar_QuandoJaEstiverEmProcessamento()
    {
        var calculo = EmProcessamento();

        Assert.Throws<TransicaoDeStatusInvalidaException>(() => calculo.IniciarProcessamento(Agora));
    }

    [Fact]
    public void Falhar_DeveRecusar_QuandoOCalculoJaEstiverConcluido()
    {
        var calculo = EmProcessamento();
        calculo.Somar(Agora);

        Assert.Throws<TransicaoDeStatusInvalidaException>(() => calculo.Falhar(MotivosDeFalha.ErroInesperado, Agora));
    }

    [Fact]
    public void Falhar_DeveEncerrarComOMotivo_QuandoOCalculoEstiverNaFila()
    {
        var calculo = Receber();
        calculo.RetirarEventos();

        calculo.Falhar(MotivosDeFalha.ErroInesperado, Agora);

        var evento = Assert.Single(Eventos(calculo));
        Assert.Equal((StatusDoCalculo.Failed, MotivosDeFalha.ErroInesperado), (calculo.Status, calculo.Motivo));
        Assert.Equal(MotivosDeFalha.ErroInesperado, evento.Registro.Motivo);
    }

    [Fact]
    public void RetirarEventos_DeveEsvaziarOsEventosPendentes()
    {
        var calculo = Receber();

        calculo.RetirarEventos();

        Assert.Empty(calculo.RetirarEventos());
    }

    [Fact]
    public void TransicaoInvalida_DeveInformarOsStatusSemDetalheInterno()
    {
        var excecao = new TransicaoDeStatusInvalidaException(StatusDoCalculo.Completed, StatusDoCalculo.Failed);

        Assert.Equal("O cálculo não pode passar de Completed para Failed.", excecao.Message);
    }
}
