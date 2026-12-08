namespace Enqueue.Domain.ViewModel.Response;

public record RespostaDeErro(string Message)
{
    public bool Success => false;
}