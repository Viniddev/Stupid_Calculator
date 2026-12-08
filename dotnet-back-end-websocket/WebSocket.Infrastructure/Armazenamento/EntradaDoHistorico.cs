using WebSocket.Domain.ValueObjects;

namespace WebSocket.Infrastructure.Armazenamento;

public class EntradaDoHistorico(DateTimeOffset criadoEm)
{
    public DateTimeOffset CriadoEm { get; } = criadoEm;
    public List<RegistroDeStatus> Registros { get; } = [];
}
