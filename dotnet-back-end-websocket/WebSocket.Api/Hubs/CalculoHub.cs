using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using WebSocket.Application.Interfaces.Mediator;
using WebSocket.Application.UseCases.ObterHistoricoDoCalculo;
using WebSocket.Domain.Constantes;

namespace WebSocket.Api.Hubs;

[AllowAnonymous]
public class CalculoHub(IMediator mediador) : Hub
{
    public async Task EntrarNoCalculo(string calculoId)
    {
        if (!Guid.TryParse(calculoId, out var id))
        {
            throw new HubException(MensagensDoHub.CalculoIdInvalido);
        }

        if (Context.Items.TryGetValue(ConstantesDoHub.ChaveDoCalculoDaConexao, out var atual) && !id.Equals(atual))
        {
            throw new HubException(MensagensDoHub.OutroCalculoNaConexao);
        }

        Context.Items[ConstantesDoHub.ChaveDoCalculoDaConexao] = id;

        // Entrar no grupo antes de ler o histórico: um status que chegue no meio vem pelo grupo, nunca se perde.
        await Groups.AddToGroupAsync(Context.ConnectionId, id.ToString(), Context.ConnectionAborted);

        var historico = await mediador.Send(new ObterHistoricoDoCalculoQuery(id), Context.ConnectionAborted);

        foreach (var status in historico)
        {
            await Clients.Caller.SendAsync(ConstantesDoHub.EventoStatusAtualizado, status, Context.ConnectionAborted);
        }
    }
}
