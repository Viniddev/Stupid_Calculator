using Enqueue.Application.Contratos;
using Enqueue.Application.Interfaces;
using Enqueue.Application.UseCases.AgendarCalculo;
using NSubstitute;

namespace Enqueue.Tests.Application.UseCases;

public class AgendarCalculoCommandHandlerTests
{
    private static readonly DateTimeOffset Agora = new(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);

    private readonly IPublicadorDeMensagem _publicador = Substitute.For<IPublicadorDeMensagem>();
    private readonly TimeProvider _relogio = Substitute.For<TimeProvider>();

    private AgendarCalculoCommandHandler CriarHandler(bool publicacaoConfirmada)
    {
        _relogio.GetUtcNow().Returns(Agora);
        _publicador
            .PublicarAsync(Arg.Any<CalculoSolicitado>(), Arg.Any<CancellationToken>())
            .Returns(publicacaoConfirmada);

        return new AgendarCalculoCommandHandler(_publicador, _relogio);
    }

    [Fact]
    public async Task Handle_DevePublicarEResponder202_QuandoOBrokerConfirmar()
    {
        var resposta = await CriarHandler(true).Handle(new AgendarCalculoCommand(6, 3), CancellationToken.None);

        var dados = resposta.Data!;
        Assert.Equal(202, resposta.StatusCode);
        Assert.Equal("Queued", dados.Status);
        Assert.NotEqual(Guid.Empty, dados.CalculoId);
        Assert.Equal((Agora, Agora), (dados.SolicitadoEm, dados.EnfileiradoEm));
        await _publicador.Received(1).PublicarAsync(
            new CalculoSolicitado(dados.CalculoId, 6, 3, Agora, Agora),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DeveResponder503SemDados_QuandoOBrokerNaoConfirmar()
    {
        var resposta = await CriarHandler(false).Handle(new AgendarCalculoCommand(6, 3), CancellationToken.None);

        Assert.Equal(503, resposta.StatusCode);
        Assert.Null(resposta.Data);
        Assert.NotNull(resposta.Message);
    }
}