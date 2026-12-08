using WebSocket.Domain.Constantes;
using WebSocket.Domain.ViewModel.Response;
using Microsoft.AspNetCore.Mvc;

namespace WebSocket.Api.Extensions;

public static class ServiceResultExtensions
{
    public static IActionResult ToActionResult<T>(this BaseResponse<T> result)
    {
        if (result.IsSuccess)
        {
            return result.StatusCode == StatusCodes.Status202Accepted
                ? ApiResult.Accepted(result.Data!)
                : ApiResult.Ok(result.Data!);
        }

        var mensagem = result.Message ?? MensagensDaApi.ErroInesperado;

        return result.StatusCode switch
        {
            StatusCodes.Status400BadRequest when result.Data is not null => ApiResult.BadRequest(mensagem, result.Data),
            StatusCodes.Status400BadRequest => ApiResult.BadRequest(mensagem),
            StatusCodes.Status404NotFound => ApiResult.NotFound(mensagem),
            _ => ApiResult.Erro(result.StatusCode, mensagem)
        };
    }
}