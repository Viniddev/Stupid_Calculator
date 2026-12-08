namespace Enqueue.Domain.ViewModel.Response;

public record AgendarCalculoResponse(
    Guid CalculoId,
    string Status,
    DateTimeOffset SolicitadoEm,
    DateTimeOffset EnfileiradoEm);