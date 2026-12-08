using WebSocket.Domain.ViewModel.Response;

namespace WebSocket.Domain.Interfaces;

public interface INotificadorDeCalculo
{
    Task NotificarAsync(StatusDoCalculoResponse status, CancellationToken cancellationToken);
}
