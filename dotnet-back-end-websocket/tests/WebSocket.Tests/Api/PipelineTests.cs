using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace WebSocket.Tests.Api;

public class PipelineTests
{
    private const string OrigemDoFront = "http://localhost:3000";
    private const string CabecalhoDeCors = "Access-Control-Allow-Origin";

    private static async Task<HttpResponseMessage> Enviar(
        HttpClient cliente,
        string rota,
        string corpo = """{"numero":1}""",
        string? origem = null)
    {
        using var requisicao = new HttpRequestMessage(HttpMethod.Post, rota)
        {
            Content = new StringContent(corpo, Encoding.UTF8, "application/json")
        };

        if (origem is not null)
        {
            requisicao.Headers.Add("Origin", origem);
        }

        return await cliente.SendAsync(requisicao);
    }

    [Theory]
    [InlineData(OrigemDoFront, true)]
    [InlineData("http://outro-site.com", false)]
    public async Task Cors_DeveLiberarApenasAOrigemDoFront(string origem, bool liberada)
    {
        using var fabrica = new FabricaDaApi();
        using var requisicao = new HttpRequestMessage(HttpMethod.Options, "/teste/eco");
        requisicao.Headers.Add("Origin", origem);
        requisicao.Headers.Add("Access-Control-Request-Method", "POST");

        var resposta = await fabrica.CreateClient().SendAsync(requisicao);

        Assert.Equal(liberada, resposta.Headers.Contains(CabecalhoDeCors));
    }

    [Fact]
    public async Task Pipeline_DeveResponderErroGenericoComCors_QuandoHouverExcecaoInesperada()
    {
        using var fabrica = new FabricaDaApi();

        var resposta = await Enviar(fabrica.CreateClient(), "/teste/erro", origem: OrigemDoFront);

        var corpo = await resposta.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.InternalServerError, resposta.StatusCode);
        Assert.Contains("\"success\":false", corpo);
        Assert.DoesNotContain("senha-do-banco", corpo);
        Assert.True(resposta.Headers.Contains(CabecalhoDeCors));
    }

    [Fact]
    public async Task Pipeline_DeveResponder400ComAMensagem_QuandoAValidacaoFalhar()
    {
        using var fabrica = new FabricaDaApi();

        var resposta = await Enviar(fabrica.CreateClient(), "/teste/validacao");

        var corpo = await resposta.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("Campo obrigatório.", corpo!["message"].ToString());
    }

    [Fact]
    public async Task Pipeline_DevePreservarOStatusSemDetalhe_QuandoORequestForRecusado()
    {
        using var fabrica = new FabricaDaApi();

        var resposta = await Enviar(fabrica.CreateClient(), "/teste/grande");

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, resposta.StatusCode);
        Assert.DoesNotContain("detalhe interno", await resposta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Pipeline_DeveResponder400SemNomesInternos_QuandoOCorpoTiverTipoErrado()
    {
        using var fabrica = new FabricaDaApi();

        var resposta = await Enviar(fabrica.CreateClient(), "/teste/eco", """{"numero":"abc"}""");

        var corpo = await resposta.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Contains("\"success\":false", corpo);
        Assert.DoesNotContain("System.", corpo);
    }

    [Fact]
    public async Task Pipeline_DeveResponder429_QuandoOLimiteForExcedido()
    {
        using var fabrica = new FabricaDaApi { RequisicoesPorMinuto = 1 };
        var cliente = fabrica.CreateClient();

        var primeira = await Enviar(cliente, "/teste/eco");
        var segunda = await Enviar(cliente, "/teste/eco");

        Assert.Equal(HttpStatusCode.Accepted, primeira.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, segunda.StatusCode);
        Assert.Contains("\"success\":false", await segunda.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Pipeline_DeveRecusar_QuandoOHostNaoForPermitido()
    {
        using var fabrica = new FabricaDaApi();
        using var requisicao = new HttpRequestMessage(HttpMethod.Post, "/teste/eco");
        requisicao.Headers.Host = "outro-site.com";

        var resposta = await fabrica.CreateClient().SendAsync(requisicao);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Theory]
    [InlineData("Development", HttpStatusCode.OK)]
    [InlineData("Production", HttpStatusCode.NotFound)]
    public async Task Swagger_DeveExistirApenasEmDesenvolvimento(string ambiente, HttpStatusCode esperado)
    {
        using var fabrica = new FabricaDaApi { Ambiente = ambiente, FrontEndUrl = OrigemDoFront };

        var resposta = await fabrica.CreateClient().GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(esperado, resposta.StatusCode);
    }

    [Theory]
    [InlineData("", 60)]
    [InlineData("nao-e-url", 60)]
    [InlineData(OrigemDoFront, 0)]
    public void Inicializacao_DeveFalhar_QuandoAConfiguracaoForInvalida(string frontEndUrl, int requisicoesPorMinuto)
    {
        using var fabrica = new FabricaDaApi
        {
            FrontEndUrl = frontEndUrl,
            RequisicoesPorMinuto = requisicoesPorMinuto
        };

        Assert.Throws<OptionsValidationException>(() => fabrica.CreateClient());
    }
}