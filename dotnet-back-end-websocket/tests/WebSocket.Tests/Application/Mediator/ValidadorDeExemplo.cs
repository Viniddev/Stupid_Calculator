using WebSocket.Application.Interfaces.Mediator;

namespace WebSocket.Tests.Application.Mediator;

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