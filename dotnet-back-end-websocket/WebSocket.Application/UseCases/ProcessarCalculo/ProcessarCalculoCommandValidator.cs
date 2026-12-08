using WebSocket.Application.Interfaces.Mediator;

namespace WebSocket.Application.UseCases.ProcessarCalculo;

public class ProcessarCalculoCommandValidator : IValidator<ProcessarCalculoCommand>
{
    public IEnumerable<string> Validar(ProcessarCalculoCommand request)
    {
        if (request.CalculoId is null || request.CalculoId == Guid.Empty)
        {
            yield return "Informe o calculoId.";
        }

        if (request.PrimeiraParcela is null)
        {
            yield return "Informe a primeira parcela.";
        }

        if (request.SegundaParcela is null)
        {
            yield return "Informe a segunda parcela.";
        }

        if (request.SolicitadoEm is null)
        {
            yield return "Informe o solicitadoEm.";
        }

        if (request.EnfileiradoEm is null)
        {
            yield return "Informe o enfileiradoEm.";
        }
    }
}
