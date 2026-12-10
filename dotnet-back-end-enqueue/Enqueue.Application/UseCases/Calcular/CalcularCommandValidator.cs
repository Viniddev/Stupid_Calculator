using Enqueue.Application.Interfaces.Mediator;

namespace Enqueue.Application.UseCases.Calcular;

public class CalcularCommandValidator : IValidator<CalcularCommand>
{
    public IEnumerable<string> Validar(CalcularCommand request)
    {
        if (request.PrimeiraParcela is null)
        {
            yield return "Informe a primeira parcela.";
        }

        if (request.SegundaParcela is null)
        {
            yield return "Informe a segunda parcela.";
        }
    }
}
