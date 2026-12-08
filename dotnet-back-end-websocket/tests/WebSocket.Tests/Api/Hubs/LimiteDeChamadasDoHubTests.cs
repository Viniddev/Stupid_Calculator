using Microsoft.AspNetCore.SignalR;
using NSubstitute;
using WebSocket.Api.Hubs;
using WebSocket.Domain.Constantes;

namespace WebSocket.Tests.Api.Hubs;

public class LimiteDeChamadasDoHubTests
{
    private readonly HubCallerContext _contexto = Substitute.For<HubCallerContext>();
    private readonly LimiteDeChamadasDoHub _filtro = new();
    private int _chamadasExecutadas;

    public LimiteDeChamadasDoHubTests()
    {
        _contexto.Items.Returns(new Dictionary<object, object?>());
    }

    private ValueTask<object?> Chamar()
    {
        var invocacao = new HubInvocationContext(
            _contexto,
            Substitute.For<IServiceProvider>(),
            Substitute.For<Hub>(),
            typeof(CalculoHub).GetMethod(nameof(CalculoHub.EntrarNoCalculo))!,
            ["id"]);

        return _filtro.InvokeMethodAsync(invocacao, _ =>
        {
            _chamadasExecutadas++;
            return ValueTask.FromResult<object?>(null);
        });
    }

    [Fact]
    public async Task InvokeMethodAsync_DeveExecutarAsChamadas_AteOLimiteDaConexao()
    {
        for (var chamada = 0; chamada < ConstantesDoHub.LimiteDeChamadasPorConexao; chamada++)
        {
            await Chamar();
        }

        Assert.Equal(ConstantesDoHub.LimiteDeChamadasPorConexao, _chamadasExecutadas);
        _contexto.DidNotReceive().Abort();
    }

    [Fact]
    public async Task InvokeMethodAsync_DeveDerrubarAConexaoSemExecutar_QuandoPassarDoLimite()
    {
        for (var chamada = 0; chamada < ConstantesDoHub.LimiteDeChamadasPorConexao; chamada++)
        {
            await Chamar();
        }

        var excecao = await Assert.ThrowsAsync<HubException>(() => Chamar().AsTask());

        Assert.Equal("Limite de chamadas excedido.", excecao.Message);
        Assert.Equal(ConstantesDoHub.LimiteDeChamadasPorConexao, _chamadasExecutadas);
        _contexto.Received(1).Abort();
    }
}
