using WebHook.Domain.ViewModel.Response;

namespace WebHook.Domain.Interfaces;

public interface INotificadorDeCalculo
{
    Task NotificarAsync(StatusDoCalculoResponse status, CancellationToken cancellationToken);
}
