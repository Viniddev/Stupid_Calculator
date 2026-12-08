using WebHook.Domain.ValueObjects;

namespace WebHook.Domain.Interfaces;

public interface IArmazenamentoDeCalculos
{
    void Registrar(Guid calculoId, RegistroDeStatus registro);

    IReadOnlyList<RegistroDeStatus> ObterHistorico(Guid calculoId);
}
