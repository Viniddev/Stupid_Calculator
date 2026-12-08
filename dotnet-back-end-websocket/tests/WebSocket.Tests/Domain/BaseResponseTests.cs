using WebSocket.Domain.ViewModel.Response;
using System.Text.Json;

namespace WebSocket.Tests.Domain;

public class BaseResponseTests
{
    [Theory]
    [InlineData(199, false)]
    [InlineData(200, true)]
    [InlineData(299, true)]
    [InlineData(300, false)]
    public void IsSuccess_DeveSerVerdadeiroApenasNaFaixa2xx(int status, bool esperado)
    {
        var resposta = new BaseResponse<string>("dado", status);

        Assert.Equal(esperado, resposta.IsSuccess);
    }

    [Fact]
    public void Construtor_DeveAssumirSucesso_QuandoNaoReceberArgumentos()
    {
        Assert.Equal(200, new BaseResponse<string>().StatusCode);
    }

    [Fact]
    public void Serializacao_NaoDeveExporOStatusInterno()
    {
        var json = JsonSerializer.Serialize(new BaseResponse<string>("dado", 400, "motivo"));

        Assert.DoesNotContain("StatusCode", json);
        Assert.DoesNotContain("IsSuccess", json);
    }
}