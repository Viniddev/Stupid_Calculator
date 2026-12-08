using System.Net;

namespace WebSocket.Tests.Api.Hubs;

public class OrigemDoHubTests
{
    private const string OrigemDoFront = "http://localhost:3000";
    private const string Negociacao = "/hubs/calculos/negotiate?negotiateVersion=1";

    private static async Task<HttpResponseMessage> Negociar(string? origem)
    {
        using var fabrica = new FabricaDaApi();
        using var requisicao = new HttpRequestMessage(HttpMethod.Post, Negociacao);

        if (origem is not null)
        {
            requisicao.Headers.Add("Origin", origem);
        }

        return await fabrica.CreateClient().SendAsync(requisicao);
    }

    [Fact]
    public async Task Hub_DeveAceitarANegociacao_QuandoAOrigemForODoFront()
    {
        var resposta = await Negociar(OrigemDoFront);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Contains("WebSockets", await resposta.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("http://outro-site.com")]
    [InlineData(null)]
    public async Task Hub_DeveRecusarCom403_QuandoAOrigemNaoForODoFront(string? origem)
    {
        var resposta = await Negociar(origem);

        Assert.Equal(HttpStatusCode.Forbidden, resposta.StatusCode);
    }

    [Fact]
    public async Task Hub_DeveOferecerApenasWebSockets()
    {
        var resposta = await Negociar(OrigemDoFront);

        var corpo = await resposta.Content.ReadAsStringAsync();
        Assert.DoesNotContain("LongPolling", corpo);
        Assert.DoesNotContain("ServerSentEvents", corpo);
    }

    [Fact]
    public async Task Cors_DeveLiberarOsCabecalhosDoClienteSignalR()
    {
        using var fabrica = new FabricaDaApi();
        using var requisicao = new HttpRequestMessage(HttpMethod.Options, Negociacao);
        requisicao.Headers.Add("Origin", OrigemDoFront);
        requisicao.Headers.Add("Access-Control-Request-Method", "POST");
        requisicao.Headers.Add("Access-Control-Request-Headers", "x-requested-with,x-signalr-user-agent");

        var resposta = await fabrica.CreateClient().SendAsync(requisicao);

        Assert.True(resposta.Headers.Contains("Access-Control-Allow-Origin"));
        Assert.False(resposta.Headers.Contains("Access-Control-Allow-Credentials"));
    }
}
