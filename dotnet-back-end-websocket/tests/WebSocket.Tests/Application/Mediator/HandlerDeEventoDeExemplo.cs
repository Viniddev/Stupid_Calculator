using WebSocket.Application.Interfaces.Mediator;

namespace WebSocket.Tests.Application.Mediator;

public class HandlerDeEventoDeExemplo(RegistroDeChamadas registro) : INotificationHandler<EventoDeExemplo>
{
    public Task Handle(EventoDeExemplo evento, CancellationToken cancellationToken)
    {
        registro.Chamadas.Add("evento");

        return Task.CompletedTask;
    }
}