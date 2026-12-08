namespace WebSocket.Application.Mediator;

// As mensagens chegam ao client: o validador não pode colocar detalhe interno nelas.
public class ValidacaoException(IReadOnlyList<string> erros) : Exception(string.Join(" ", erros))
{
    public IReadOnlyList<string> Erros { get; } = erros;
}