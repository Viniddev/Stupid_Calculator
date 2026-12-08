using WebHook.Domain.ValueObjects;

namespace WebHook.Domain.ViewModel.Response;

public record StatusDoCalculoResponse(
    Guid CalculoId,
    string Status,
    DateTimeOffset OcorridoEm,
    int? Soma,
    string? Motivo)
{
    public static StatusDoCalculoResponse De(Guid calculoId, RegistroDeStatus registro) =>
        new(calculoId, registro.Status.ToString(), registro.OcorridoEm, registro.Soma, registro.Motivo);
}
