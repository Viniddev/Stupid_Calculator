using WebSocket.Application.UseCases.ProcessarCalculo;

namespace WebSocket.Tests.Application.UseCases;

public class ProcessarCalculoCommandValidatorTests
{
    private static readonly DateTimeOffset SolicitadoEm = new(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);

    private static readonly ProcessarCalculoCommand Valido = new(
        Guid.Parse("3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11"),
        2,
        3,
        SolicitadoEm,
        SolicitadoEm.AddMilliseconds(10));

    private readonly ProcessarCalculoCommandValidator _validador = new();

    public static TheoryData<ProcessarCalculoCommand, string> MensagensIncompletas => new()
    {
        { Valido with { CalculoId = null }, "Informe o calculoId." },
        { Valido with { CalculoId = Guid.Empty }, "Informe o calculoId." },
        { Valido with { PrimeiraParcela = null }, "Informe a primeira parcela." },
        { Valido with { SegundaParcela = null }, "Informe a segunda parcela." },
        { Valido with { SolicitadoEm = null }, "Informe o solicitadoEm." },
        { Valido with { EnfileiradoEm = null }, "Informe o enfileiradoEm." },
    };

    [Fact]
    public void Validar_NaoDeveApontarErros_QuandoAMensagemEstiverCompleta()
    {
        Assert.Empty(_validador.Validar(Valido));
    }

    [Theory]
    [MemberData(nameof(MensagensIncompletas))]
    public void Validar_DeveRecusar_QuandoFaltarUmCampo(ProcessarCalculoCommand comando, string erroEsperado)
    {
        Assert.Equal([erroEsperado], _validador.Validar(comando));
    }
}
