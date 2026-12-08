using WebHook.Application.Interfaces.Mediator;
using WebHook.Application.Mediator;

namespace WebHook.Tests.Application.Mediator;

public class BehaviorDeExemplo(string nome, RegistroDeChamadas registro)
    : IPipelineBehavior<PedidoDeExemplo, string>
{
    public async Task<string> Handle(
        PedidoDeExemplo request,
        RequestHandlerDelegate<string> proximo,
        CancellationToken cancellationToken)
    {
        registro.Chamadas.Add($"antes {nome}");
        var resposta = await proximo();
        registro.Chamadas.Add($"depois {nome}");

        return resposta;
    }
}