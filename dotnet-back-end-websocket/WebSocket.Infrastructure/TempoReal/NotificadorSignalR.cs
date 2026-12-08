using Microsoft.AspNetCore.SignalR;
using WebSocket.Domain.Constantes;
using WebSocket.Domain.Interfaces;
using WebSocket.Domain.ViewModel.Response;

namespace WebSocket.Infrastructure.TempoReal;

// Genérico sobre o hub para a Infrastructure não referenciar a Api, onde o hub mora.
public class NotificadorSignalR<THub>(IHubContext<THub> contextoDoHub) : INotificadorDeCalculo
    where THub : Hub
{
    public Task NotificarAsync(StatusDoCalculoResponse status, CancellationToken cancellationToken) =>
        contextoDoHub.Clients
            .Group(status.CalculoId.ToString())
            .SendAsync(ConstantesDoHub.EventoStatusAtualizado, status, cancellationToken);
}
