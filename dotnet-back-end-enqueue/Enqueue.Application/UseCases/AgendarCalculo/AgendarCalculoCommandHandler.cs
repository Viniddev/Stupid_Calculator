using Enqueue.Application.Contratos;
using Enqueue.Application.Interfaces;
using Enqueue.Application.Interfaces.Mediator;
using Enqueue.Domain.Entities;
using Enqueue.Domain.ViewModel.Response;

namespace Enqueue.Application.UseCases.AgendarCalculo;

public class AgendarCalculoCommandHandler(IPublicadorDeMensagem publicador, TimeProvider relogio)
    : IRequestHandler<AgendarCalculoCommand, BaseResponse<AgendarCalculoResponse>>
{
    private const string FalhaAoEnfileirar = "Não foi possível enfileirar o cálculo.";

    public async Task<BaseResponse<AgendarCalculoResponse>> Handle(
        AgendarCalculoCommand request,
        CancellationToken cancellationToken)
    {
        var agora = relogio.GetUtcNow();

        var mensagem = new CalculoSolicitado(
            Guid.NewGuid(),
            request.PrimeiraParcela!.Value,
            request.SegundaParcela!.Value,
            agora,
            agora);

        if (!await publicador.PublicarAsync(mensagem, cancellationToken))
        {
            return new BaseResponse<AgendarCalculoResponse>(null, 503, FalhaAoEnfileirar);
        }

        var dados = new AgendarCalculoResponse(
            mensagem.CalculoId,
            nameof(StatusDoCalculo.Queued),
            mensagem.SolicitadoEm,
            mensagem.EnfileiradoEm);

        return new BaseResponse<AgendarCalculoResponse>(dados, 202);
    }
}