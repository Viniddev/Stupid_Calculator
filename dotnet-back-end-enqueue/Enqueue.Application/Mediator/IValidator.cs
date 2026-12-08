namespace Enqueue.Application.Mediator;

public interface IValidator<in TRequest>
{
    IEnumerable<string> Validar(TRequest request);
}