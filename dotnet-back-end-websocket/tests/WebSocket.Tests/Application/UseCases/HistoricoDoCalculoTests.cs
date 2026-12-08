using NSubstitute;
using WebHook.Application.UseCases.ObterHistoricoDoCalculo;
using WebHook.Application.UseCases.ProcessarCalculo;
using WebHook.Domain.Entities;
using WebHook.Domain.Eventos;
using WebHook.Domain.Interfaces;
using WebHook.Domain.ValueObjects;
using WebHook.Domain.ViewModel.Response;

namespace WebHook.Tests.Application.UseCases;

public class HistoricoDoCalculoTests
{
    private static readonly Guid CalculoId = Guid.Parse("3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11");
    private static readonly DateTimeOffset OcorridoEm = new(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);

    private readonly IArmazenamentoDeCalculos _armazenamento = Substitute.For<IArmazenamentoDeCalculos>();

    private readonly INotificadorDeCalculo _notificador = Substitute.For<INotificadorDeCalculo>();

    [Fact]
    public async Task AtualizarHistoricoENotificar_DeveGravarEAvisarOFront()
    {
        var registro = new RegistroDeStatus(StatusDoCalculo.Completed, OcorridoEm, 9, null);

        await new AtualizarHistoricoENotificarHandler(_armazenamento, _notificador)
            .Handle(new StatusDoCalculoAlterado(CalculoId, registro), CancellationToken.None);

        _armazenamento.Received(1).Registrar(CalculoId, registro);
        await _notificador.Received(1).NotificarAsync(
            new StatusDoCalculoResponse(CalculoId, "Completed", OcorridoEm, 9, null),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AtualizarHistoricoENotificar_DeveGravarAntesDeAvisar()
    {
        var ordem = new List<string>();
        _armazenamento
            .When(armazenamento => armazenamento.Registrar(Arg.Any<Guid>(), Arg.Any<RegistroDeStatus>()))
            .Do(_ => ordem.Add("gravou"));
        _notificador
            .When(notificador => notificador.NotificarAsync(Arg.Any<StatusDoCalculoResponse>(), Arg.Any<CancellationToken>()))
            .Do(_ => ordem.Add("avisou"));
        var registro = new RegistroDeStatus(StatusDoCalculo.Processing, OcorridoEm, null, null);

        await new AtualizarHistoricoENotificarHandler(_armazenamento, _notificador)
            .Handle(new StatusDoCalculoAlterado(CalculoId, registro), CancellationToken.None);

        Assert.Equal(["gravou", "avisou"], ordem);
    }

    [Fact]
    public async Task ObterHistorico_DeveDevolverOsRegistrosNoFormatoDoEvento()
    {
        _armazenamento.ObterHistorico(CalculoId).Returns(
        [
            new RegistroDeStatus(StatusDoCalculo.Processing, OcorridoEm, null, null),
            new RegistroDeStatus(StatusDoCalculo.Failed, OcorridoEm, null, MotivosDeFalha.SomaForaDoLimite),
        ]);

        var historico = await new ObterHistoricoDoCalculoQueryHandler(_armazenamento)
            .Handle(new ObterHistoricoDoCalculoQuery(CalculoId), CancellationToken.None);

        Assert.Equal(
            [
                new StatusDoCalculoResponse(CalculoId, "Processing", OcorridoEm, null, null),
                new StatusDoCalculoResponse(CalculoId, "Failed", OcorridoEm, null, MotivosDeFalha.SomaForaDoLimite),
            ],
            historico);
    }

    [Fact]
    public async Task ObterHistorico_DeveDevolverListaVazia_QuandoOCalculoNaoExistir()
    {
        _armazenamento.ObterHistorico(CalculoId).Returns([]);

        var historico = await new ObterHistoricoDoCalculoQueryHandler(_armazenamento)
            .Handle(new ObterHistoricoDoCalculoQuery(CalculoId), CancellationToken.None);

        Assert.Empty(historico);
    }
}
