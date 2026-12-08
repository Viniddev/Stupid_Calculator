using WebHook.Application.Interfaces.Mediator;
using WebHook.Domain.ViewModel.Response;

namespace WebHook.Application.UseCases.ObterHistoricoDoCalculo;

public record ObterHistoricoDoCalculoQuery(Guid CalculoId) : IRequest<IReadOnlyList<StatusDoCalculoResponse>>;
