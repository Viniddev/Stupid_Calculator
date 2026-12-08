using WebSocket.Application.Interfaces.Mediator;
using WebSocket.Domain.Entities;

namespace WebSocket.Application.UseCases.ProcessarCalculo;

public record ProcessarCalculoCommand(
    Guid? CalculoId,
    int? PrimeiraParcela,
    int? SegundaParcela,
    DateTimeOffset? SolicitadoEm,
    DateTimeOffset? EnfileiradoEm) : IRequest<StatusDoCalculo>;
