using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WebSocket.Application.Interfaces.Mediator;
using WebSocket.Domain.Entities;
using WebSocket.Domain.ViewModel.Request;

namespace WebSocket.Application.UseCases.ProcessarCalculo;

public class ProcessarCalculoCommandHandler(
    IPublicadorDeEventosDoCalculo publicador,
    TimeProvider relogio,
    IOptions<OpcoesDoProcessamento> opcoes,
    ILogger<ProcessarCalculoCommandHandler> logger)
    : IRequestHandler<ProcessarCalculoCommand, StatusDoCalculo>
{
    public async Task<StatusDoCalculo> Handle(ProcessarCalculoCommand request, CancellationToken cancellationToken)
    {
        var calculo = Calculo.Receber(
            request.CalculoId!.Value,
            request.PrimeiraParcela!.Value,
            request.SegundaParcela!.Value,
            request.SolicitadoEm!.Value,
            request.EnfileiradoEm!.Value);

        try
        {
            await publicador.PublicarAsync(calculo, cancellationToken);

            await Task.Delay(opcoes.Value.AtrasoNaFila, relogio, cancellationToken);

            calculo.IniciarProcessamento(relogio.GetUtcNow());
            await publicador.PublicarAsync(calculo, cancellationToken);

            await Task.Delay(opcoes.Value.AtrasoDoProcessamento, relogio, cancellationToken);

            calculo.Somar(relogio.GetUtcNow());
            await publicador.PublicarAsync(calculo, cancellationToken);
        }
        catch (Exception excecao) when (!cancellationToken.IsCancellationRequested && !calculo.Encerrado)
        {
            logger.LogError(excecao, "Falha ao processar o cálculo {CalculoId}.", calculo.CalculoId);
            calculo.Falhar(MotivosDeFalha.ErroInesperado, relogio.GetUtcNow());
            await publicador.PublicarAsync(calculo, CancellationToken.None);
            throw;
        }

        return calculo.Status;
    }
}
