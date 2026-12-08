using NSubstitute;
using WebHook.Application.Interfaces.Mediator;
using WebHook.Application.UseCases.ProcessarCalculo;
using WebHook.Domain.Entities;
using WebHook.Domain.Eventos;
using WebHook.Domain.Interfaces;

namespace WebHook.Tests.Application.UseCases;

public class PublicadorDeEventosDoCalculoTests
{
    private static readonly DateTimeOffset SolicitadoEm = new(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);

    private readonly IMediator _mediador = Substitute.For<IMediator>();

    private static Calculo NovoCalculo() =>
        Calculo.Receber(Guid.NewGuid(), 6, 3, SolicitadoEm, SolicitadoEm.AddMilliseconds(10));

    [Fact]
    public async Task PublicarAsync_DevePublicarCadaEventoNaOrdem()
    {
        var publicados = new List<StatusDoCalculo>();
        _mediador
            .When(mediador => mediador.Publish(Arg.Any<IEventoDeDominio>(), Arg.Any<CancellationToken>()))
            .Do(chamada => publicados.Add(((StatusDoCalculoAlterado)chamada.Arg<IEventoDeDominio>()).Registro.Status));

        await new PublicadorDeEventosDoCalculo(_mediador).PublicarAsync(NovoCalculo(), CancellationToken.None);

        Assert.Equal([StatusDoCalculo.Requested, StatusDoCalculo.Queued], publicados);
    }

    [Fact]
    public async Task PublicarAsync_NaoDeveRepublicar_QuandoNaoHouverNovasTransicoes()
    {
        var calculo = NovoCalculo();
        var publicador = new PublicadorDeEventosDoCalculo(_mediador);
        await publicador.PublicarAsync(calculo, CancellationToken.None);

        await publicador.PublicarAsync(calculo, CancellationToken.None);

        await _mediador.Received(2).Publish(Arg.Any<IEventoDeDominio>(), Arg.Any<CancellationToken>());
    }
}
