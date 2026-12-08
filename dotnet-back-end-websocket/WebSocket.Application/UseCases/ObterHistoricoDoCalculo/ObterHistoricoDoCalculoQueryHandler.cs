using WebSocket.Application.Interfaces.Mediator;
using WebSocket.Domain.Interfaces;
using WebSocket.Domain.ViewModel.Response;

namespace WebSocket.Application.UseCases.ObterHistoricoDoCalculo;

public class ObterHistoricoDoCalculoQueryHandler(IArmazenamentoDeCalculos armazenamento)
    : IRequestHandler<ObterHistoricoDoCalculoQuery, IReadOnlyList<StatusDoCalculoResponse>>
{
    public Task<IReadOnlyList<StatusDoCalculoResponse>> Handle(
        ObterHistoricoDoCalculoQuery request,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<StatusDoCalculoResponse> historico = [.. armazenamento
            .ObterHistorico(request.CalculoId)
            .Select(registro => StatusDoCalculoResponse.De(request.CalculoId, registro))];

        return Task.FromResult(historico);
    }
}
