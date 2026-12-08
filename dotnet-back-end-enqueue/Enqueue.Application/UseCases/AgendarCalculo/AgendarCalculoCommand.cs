using Enqueue.Application.Interfaces.Mediator;
using Enqueue.Domain.ViewModel.Response;

namespace Enqueue.Application.UseCases.AgendarCalculo;

// Parcelas anuláveis para que campo ausente seja recusado em vez de virar zero.
public record AgendarCalculoCommand(int? PrimeiraParcela, int? SegundaParcela)
    : IRequest<BaseResponse<AgendarCalculoResponse>>;