namespace Enqueue.Application.Interfaces.Mediator;

public interface IValidator<in TRequest>
{
    IEnumerable<string> Validar(TRequest request);
}