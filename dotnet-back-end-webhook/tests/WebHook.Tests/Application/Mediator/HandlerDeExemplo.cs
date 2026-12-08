using WebHook.Application.Interfaces.Mediator;

namespace WebHook.Tests.Application.Mediator;

public class HandlerDeExemplo(RegistroDeChamadas registro) : IRequestHandler<PedidoDeExemplo, string>
{
    public Task<string> Handle(PedidoDeExemplo request, CancellationToken cancellationToken)
    {
        registro.Chamadas.Add("handler");
        registro.UltimoToken = cancellationToken;

        return Task.FromResult($"recebido: {request.Texto}");
    }
}