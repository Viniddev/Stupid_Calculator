namespace WebSocket.Domain.ViewModel.Request;

// Classe, e não record: o ToString gerado de um record exporia a Senha em logs e exceções.
public class OpcoesDoRabbitMq
{
    public string Host { get; set; } = string.Empty;
    public int Porta { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}
