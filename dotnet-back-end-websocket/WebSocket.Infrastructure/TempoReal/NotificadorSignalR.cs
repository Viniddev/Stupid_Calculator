using Microsoft.AspNetCore.SignalR;
using WebHook.Domain.Constantes;
using WebHook.Domain.Interfaces;
using WebHook.Domain.ViewModel.Response;

namespace WebHook.Infrastructure.TempoReal;

// Genérico sobre o hub para a Infrastructure não referenciar a Api, onde o hub mora.
public class NotificadorSignalR<THub>(IHubContext<THub> contextoDoHub) : INotificadorDeCalculo
    where THub : Hub
{
    public Task NotificarAsync(StatusDoCalculoResponse status, CancellationToken cancellationToken) =>
        contextoDoHub.Clients
            .Group(status.CalculoId.ToString())
            .SendAsync(ConstantesDoHub.EventoStatusAtualizado, status, cancellationToken);
}
