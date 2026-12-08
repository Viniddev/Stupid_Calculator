using WebHook.Application.Interfaces.Mediator;

namespace WebHook.Tests.Application.Mediator;

public class ValidadorDeExemplo : IValidator<PedidoDeExemplo>
{
    public IEnumerable<string> Validar(PedidoDeExemplo request)
    {
        if (string.IsNullOrWhiteSpace(request.Texto))
        {
            yield return "Texto obrigatório.";
        }
    }
}