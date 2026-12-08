using Enqueue.Application.Interfaces.Mediator;

namespace Enqueue.Tests.Application.Mediator;

public class HandlerDeEventoDeExemplo(RegistroDeChamadas registro) : INotificationHandler<EventoDeExemplo>
{
    public Task Handle(EventoDeExemplo evento, CancellationToken cancellationToken)
    {
        registro.Chamadas.Add("evento");

        return Task.CompletedTask;
    }
}