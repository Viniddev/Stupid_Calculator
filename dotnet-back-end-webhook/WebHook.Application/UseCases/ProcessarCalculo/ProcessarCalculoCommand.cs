using WebHook.Application.Interfaces.Mediator;
using WebHook.Domain.Entities;

namespace WebHook.Application.UseCases.ProcessarCalculo;

public record ProcessarCalculoCommand(
    Guid? CalculoId,
    int? PrimeiraParcela,
    int? SegundaParcela,
    DateTimeOffset? SolicitadoEm,
    DateTimeOffset? EnfileiradoEm) : IRequest<StatusDoCalculo>;
