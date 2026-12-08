using WebSocket.Application.Interfaces.Mediator;
using WebSocket.Application.Mediator;
using WebSocket.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace WebSocket.Tests.Application.Mediator;

public class MediadorTests
{
    private readonly RegistroDeChamadas _registro = new();

    private IMediator CriarMediator(Action<IServiceCollection>? configurar = null)
    {
        var services = new ServiceCollection();
        services.AddSingleton(_registro);
        services.AddMediator(typeof(MediadorTests).Assembly);
        configurar?.Invoke(services);

        return services.BuildServiceProvider().CreateScope().ServiceProvider.GetRequiredService<IMediator>();
    }

    [Fact]
    public async Task Send_DeveDevolverRespostaEPropagarOToken_QuandoHouverHandler()
    {
        using var origem = new CancellationTokenSource();

        var resposta = await CriarMediator().Send(new PedidoDeExemplo("oi"), origem.Token);

        Assert.Equal("recebido: oi", resposta);
        Assert.Equal(origem.Token, _registro.UltimoToken);
    }

    [Fact]
    public async Task Send_DeveLancarInvalidOperationException_QuandoNaoHouverHandler()
    {
        var mediator = CriarMediator();

        await Assert.ThrowsAsync<InvalidOperationException>(() => mediator.Send(new PedidoSemHandler()));
    }

    [Fact]
    public async Task Send_NaoDeveExecutarOHandler_QuandoOPedidoForInvalido()
    {
        var mediator = CriarMediator();

        var excecao = await Assert.ThrowsAsync<ValidacaoException>(() => mediator.Send(new PedidoDeExemplo(" ")));

        Assert.Equal(["Texto obrigatório."], excecao.Erros);
        Assert.Empty(_registro.Chamadas);
    }

    [Fact]
    public async Task Send_DeveExecutarNaOrdemDeRegistro_QuandoHouverBehaviors()
    {
        var mediator = CriarMediator(services =>
        {
            services.AddSingleton<IPipelineBehavior<PedidoDeExemplo, string>>(
                new BehaviorDeExemplo("primeiro", _registro));
            services.AddSingleton<IPipelineBehavior<PedidoDeExemplo, string>>(
                new BehaviorDeExemplo("segundo", _registro));
        });

        await mediator.Send(new PedidoDeExemplo("oi"));

        Assert.Equal(
            ["antes primeiro", "antes segundo", "handler", "depois segundo", "depois primeiro"],
            _registro.Chamadas);
    }

    [Fact]
    public async Task Publish_DeveChamarTodos_QuandoHouverVariosHandlers()
    {
        var mediator = CriarMediator(services =>
            services.AddTransient<INotificationHandler<EventoDeExemplo>, HandlerDeEventoDeExemplo>());
        IEventoDeDominio evento = new EventoDeExemplo();

        await mediator.Publish(evento);

        Assert.Equal(["evento", "evento"], _registro.Chamadas);
    }

    [Fact]
    public async Task Publish_NaoDeveFazerNada_QuandoNaoHouverHandler()
    {
        await CriarMediator().Publish(new EventoSemHandler());

        Assert.Empty(_registro.Chamadas);
    }

    [Fact]
    public async Task SendEPublish_DevemLancarArgumentNullException_QuandoReceberemNulo()
    {
        var mediator = CriarMediator();

        await Assert.ThrowsAsync<ArgumentNullException>(() => mediator.Send<string>(null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => mediator.Publish(null!));
    }
}