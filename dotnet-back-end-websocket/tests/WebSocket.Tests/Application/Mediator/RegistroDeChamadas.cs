namespace WebSocket.Tests.Application.Mediator;

public class RegistroDeChamadas
{
    public List<string> Chamadas { get; } = [];
    public CancellationToken UltimoToken { get; set; }
}