using Enqueue.Application.Mediator;
using Enqueue.Domain.Constantes;
using Enqueue.Domain.ViewModel.Response;
using Microsoft.AspNetCore.Diagnostics;

namespace Enqueue.Api.Common;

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