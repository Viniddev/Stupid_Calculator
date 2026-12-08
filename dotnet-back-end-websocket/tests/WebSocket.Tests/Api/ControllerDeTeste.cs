using WebSocket.Api.Extensions;
using WebSocket.Application.Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebSocket.Tests.Api;

[ApiController]
[Route("teste")]
public class ControllerDeTeste : ControllerBase
{
    [HttpPost("eco")]
    public IActionResult Eco(CorpoDeTeste corpo) => ApiResult.Accepted(corpo);

    [HttpPost("erro")]
    public IActionResult Erro() => throw new InvalidOperationException("senha-do-banco");

    [HttpPost("validacao")]
    public IActionResult Validacao() => throw new ValidacaoException(["Campo obrigatório."]);

    [HttpPost("grande")]
    public IActionResult Grande() => throw new BadHttpRequestException("detalhe interno", 413);
}