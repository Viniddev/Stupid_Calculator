using WebSocket.Application.Interfaces.Mediator;

namespace WebSocket.Application.Mediator;

public class ValidacaoBehavior<TRequest, TResposta>(IEnumerable<IValidator<TRequest>> validadores)
    : IPipelineBehavior<TRequest, TResposta>
    where TRequest : IRequest<TResposta>
{
    public Task<TResposta> Handle(
        TRequest request,
        RequestHandlerDelegate<TResposta> proximo,
        CancellationToken cancellationToken)
    {
        string[] erros = [.. validadores.SelectMany(validador => validador.Validar(request))];

        return erros.Length == 0 ? proximo() : throw new ValidacaoException(erros);
    }
}