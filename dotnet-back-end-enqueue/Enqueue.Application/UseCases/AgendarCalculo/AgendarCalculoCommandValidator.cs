using Enqueue.Application.Interfaces.Mediator;

namespace Enqueue.Application.UseCases.AgendarCalculo;

public class AgendarCalculoCommandValidator : IValidator<AgendarCalculoCommand>
{
    public IEnumerable<string> Validar(AgendarCalculoCommand request)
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