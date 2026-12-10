using Enqueue.Application.Interfaces.Mediator;
using Enqueue.Domain.ViewModel.Response;

namespace Enqueue.Application.UseCases.Calcular;

public record CalcularCommand(int? PrimeiraParcela, int? SegundaParcela)
    : IRequest<BaseResponse<CalcularResponse>>;