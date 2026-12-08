using WebHook.Application.Interfaces.Mediator;
using WebHook.Domain.Eventos;
using WebHook.Domain.Interfaces;
using WebHook.Domain.ViewModel.Response;

namespace WebHook.Application.UseCases.ProcessarCalculo;

// Um handler só, para garantir a ordem: gravar antes de avisar. Se o aviso viesse primeiro, um front que
// entrasse no grupo logo depois leria um histórico sem esse status e o perderia (docs/tempo-real.md).
public class AtualizarHistoricoENotificarHandler(
    IArmazenamentoDeCalculos armazenamento,
    INotificadorDeCalculo notificador) : INotificationHandler<StatusDoCalculoAlterado>
{
    public async Task Handle(StatusDoCalculoAlterado evento, CancellationToken cancellationToken)
    {
        armazenamento.Registrar(evento.CalculoId, evento.Registro);

        await notificador.NotificarAsync(
            StatusDoCalculoResponse.De(evento.CalculoId, evento.Registro),
            cancellationToken);
    }
}
