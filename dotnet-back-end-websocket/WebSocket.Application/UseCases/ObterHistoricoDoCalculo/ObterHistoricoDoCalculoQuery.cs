using WebSocket.Application.Interfaces.Mediator;
using WebSocket.Domain.ViewModel.Response;

namespace WebSocket.Application.UseCases.ObterHistoricoDoCalculo;

public record ObterHistoricoDoCalculoQuery(Guid CalculoId) : IRequest<IReadOnlyList<StatusDoCalculoResponse>>;
