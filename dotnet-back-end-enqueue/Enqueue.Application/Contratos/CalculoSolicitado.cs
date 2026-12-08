namespace Enqueue.Application.Contratos;

// A API de notificação tem uma cópia deste contrato: mudou aqui, muda lá.
public record CalculoSolicitado(
    Guid CalculoId,
    int PrimeiraParcela,
    int SegundaParcela,
    DateTimeOffset SolicitadoEm,
    DateTimeOffset EnfileiradoEm);