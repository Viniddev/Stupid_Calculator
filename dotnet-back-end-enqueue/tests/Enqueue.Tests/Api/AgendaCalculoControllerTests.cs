using Enqueue.Application.Contratos;
using Enqueue.Application.Interfaces;
using NSubstitute;
using System.Net;
using System.Text;

namespace Enqueue.Tests.Api;

public class AgendaCalculoControllerTests
{
    private const string Rota = "/api/v1/agendar-calculo";
    private const string PedidoValido = """{"primeiraParcela":6,"segundaParcela":3}""";

    private static IPublicadorDeMensagem CriarPublicador(bool confirmado)
    {
        var publicador = Substitute.For<IPublicadorDeMensagem>();
        publicador
            .PublicarAsync(Arg.Any<CalculoSolicitado>(), Arg.Any<CancellationToken>())
            .Returns(confirmado);

        return publicador;
    }

    private static async Task<(HttpStatusCode Status, string Corpo)> Enviar(
        IPublicadorDeMensagem? publicador,
        string corpo)
    {
        using var fabrica = new FabricaDaApi { Publicador = publicador };
        using var conteudo = new StringContent(corpo, Encoding.UTF8, "application/json");

        var resposta = await fabrica.CreateClient().PostAsync(Rota, conteudo);

        return (resposta.StatusCode, await resposta.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Agendar_DeveResponder202NoEnvelope_QuandoOPedidoForValido()
    {
        var (status, corpo) = await Enviar(CriarPublicador(true), PedidoValido);

        Assert.Equal(HttpStatusCode.Accepted, status);
        Assert.Contains("\"success\":true", corpo);
        Assert.Contains("\"status\":\"Queued\"", corpo);
        Assert.Contains("\"calculoId\":", corpo);
    }

    [Theory]
    [InlineData("""{"primeiraParcela":6}""")]
    [InlineData("""{"primeiraParcela":2147483648,"segundaParcela":1}""")]
    [InlineData("""{"primeiraParcela":1.5,"segundaParcela":1}""")]
    public async Task Agendar_DeveResponder400SemPublicar_QuandoOPedidoForInvalido(string pedido)
    {
        var publicador = CriarPublicador(true);

        var (status, corpo) = await Enviar(publicador, pedido);

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Contains("\"success\":false", corpo);
        await publicador.DidNotReceiveWithAnyArgs().PublicarAsync(default!, default);
    }

    [Fact]
    public async Task Agendar_DeveResponder503_QuandoOBrokerNaoConfirmar()
    {
        var (status, corpo) = await Enviar(CriarPublicador(false), PedidoValido);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
        Assert.Contains("\"success\":false", corpo);
    }

    [Fact]
    public async Task Agendar_NaoDeveResponderQueued_EnquantoOPublicadorNaoForImplementado()
    {
        var (status, corpo) = await Enviar(null, PedidoValido);

        Assert.Equal(HttpStatusCode.InternalServerError, status);
        Assert.DoesNotContain("Queued", corpo);
    }
}