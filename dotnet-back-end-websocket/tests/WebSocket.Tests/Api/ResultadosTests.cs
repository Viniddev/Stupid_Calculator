using WebSocket.Api.Extensions;
using WebSocket.Domain.ViewModel.Response;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace WebSocket.Tests.Api;

public class ResultadosTests
{
    private static (int? Status, string Json) Ler(IActionResult resultado)
    {
        var json = Assert.IsType<JsonResult>(resultado);

        return (json.StatusCode, JsonSerializer.Serialize(json.Value));
    }

    [Fact]
    public void ApiResult_DeveUsarOEnvelope_QuandoForSucesso()
    {
        Assert.Equal((200, """{"success":true,"data":1}"""), Ler(ApiResult.Ok(1)));
        Assert.Equal((200, """{"success":true,"data":1,"message":"feito"}"""), Ler(ApiResult.Ok(1, "feito")));
        Assert.Equal((202, """{"success":true,"data":1}"""), Ler(ApiResult.Accepted(1)));
    }

    [Fact]
    public void ApiResult_DeveUsarOEnvelope_QuandoForFalha()
    {
        Assert.Equal((404, """{"success":false,"message":"x"}"""), Ler(ApiResult.NotFound("x")));
        Assert.Equal((400, """{"success":false,"message":"x"}"""), Ler(ApiResult.BadRequest("x")));
        Assert.Equal((400, """{"success":false,"message":"x","data":1}"""), Ler(ApiResult.BadRequest("x", 1)));
        Assert.Equal((503, """{"success":false,"message":"x"}"""), Ler(ApiResult.Erro(503, "x")));
    }

    [Theory]
    [InlineData(200)]
    [InlineData(202)]
    [InlineData(404)]
    [InlineData(503)]
    public void ToActionResult_DevePreservarOStatus(int status)
    {
        var resposta = new BaseResponse<string>("dado", status, "motivo");

        Assert.Equal(status, Ler(resposta.ToActionResult()).Status);
    }

    [Fact]
    public void ToActionResult_DeveDevolverOsDados_QuandoARequisicaoForInvalida()
    {
        var resposta = new BaseResponse<string>("campo", 400, "motivo");

        Assert.Equal((400, """{"success":false,"message":"motivo","data":"campo"}"""), Ler(resposta.ToActionResult()));
    }

    [Fact]
    public void ToActionResult_DeveUsarMensagemGenerica_QuandoAFalhaNaoTiverMensagem()
    {
        var (status, json) = Ler(new BaseResponse<string>(null, 400).ToActionResult());

        Assert.Equal(400, status);
        Assert.Contains("Erro inesperado.", json);
    }
}