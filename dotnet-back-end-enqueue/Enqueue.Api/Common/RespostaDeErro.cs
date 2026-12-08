namespace Enqueue.Api.Common;

public record RespostaDeErro(string Message)
{
    public bool Success => false;
}