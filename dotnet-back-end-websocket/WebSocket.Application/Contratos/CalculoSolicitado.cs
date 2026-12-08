namespace WebSocket.Application.Contratos;

// A API de enfileiramento tem uma cópia deste contrato: mudou lá, muda aqui.
// Campos anuláveis para que campo ausente na mensagem seja recusado em vez de virar zero.
public record CalculoSolicitado(
    Guid? CalculoId,
    int? PrimeiraParcela,
    int? SegundaParcela,
    DateTimeOffset? SolicitadoEm,
    DateTimeOffset? EnfileiradoEm);
