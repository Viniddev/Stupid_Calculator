using Microsoft.AspNetCore.SignalR;
using WebSocket.Domain.Constantes;

namespace WebSocket.Api.Hubs;

// O rate limit HTTP só enxerga a abertura da conexão; as chamadas pelo websocket são contadas aqui.
// Sem concorrência no contador: o SignalR executa uma chamada por vez em cada conexão.
public class LimiteDeChamadasDoHub : IHubFilter
{
    public async ValueTask<object?> InvokeMethodAsync(
        HubInvocationContext invocationContext,
        Func<HubInvocationContext, ValueTask<object?>> next)
    {
        var itens = invocationContext.Context.Items;
        var chamadas = itens.TryGetValue(ConstantesDoHub.ChaveDeChamadasDaConexao, out var valor) ? (int)valor! : 0;

        if (chamadas >= ConstantesDoHub.LimiteDeChamadasPorConexao)
        {
            invocationContext.Context.Abort();
            throw new HubException(MensagensDoHub.LimiteDeChamadasExcedido);
        }

        itens[ConstantesDoHub.ChaveDeChamadasDaConexao] = chamadas + 1;

        return await next(invocationContext);
    }
}
