using WebSocket.Application.Mediator;
using WebSocket.Domain.Constantes;
using WebSocket.Domain.ViewModel.Response;
using Microsoft.AspNetCore.Diagnostics;

namespace WebSocket.Api.Common;

public class ManipuladorDeExcecoes : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, mensagem) = exception switch
        {
            ValidacaoException validacao => (StatusCodes.Status400BadRequest, validacao.Message),
            BadHttpRequestException requisicao => (requisicao.StatusCode, MensagensDaApi.RequisicaoInvalida),
            _ => (StatusCodes.Status500InternalServerError, MensagensDaApi.ErroInesperado)
        };

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(new RespostaDeErro(mensagem), cancellationToken);

        return true;
    }
}