namespace WebSocket.Domain.ViewModel.Request;

// Atrasos propositais (DEC-01) para cada etapa da linha do tempo ser visível no front; zero nos testes.
public class OpcoesDoProcessamento
{
    public TimeSpan AtrasoNaFila { get; set; }
    public TimeSpan AtrasoDoProcessamento { get; set; }
}
