using WebSocket.Domain.ValueObjects;

namespace WebSocket.Domain.Interfaces;

public interface IArmazenamentoDeCalculos
{
    void Registrar(Guid calculoId, RegistroDeStatus registro);

    IReadOnlyList<RegistroDeStatus> ObterHistorico(Guid calculoId);
}
