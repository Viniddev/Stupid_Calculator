using System.Text.Json;
using WebSocket.Application.Contratos;

namespace WebSocket.Tests.Application.Contratos;

public class CalculoSolicitadoTests
{
    private const string JsonDocumentado = """
        {
          "calculoId": "3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11",
          "primeiraParcela": 2,
          "segundaParcela": 3,
          "solicitadoEm": "2026-12-07T12:00:00Z",
          "enfileiradoEm": "2026-12-07T12:00:00.010Z"
        }
        """;

    [Fact]
    public void Contrato_DeveLerExatamenteOJsonDocumentado()
    {
        var mensagem = JsonSerializer.Deserialize<CalculoSolicitado>(JsonDocumentado, JsonSerializerOptions.Web);

        var solicitadoEm = new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);
        Assert.Equal(
            new CalculoSolicitado(
                Guid.Parse("3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11"),
                2,
                3,
                solicitadoEm,
                solicitadoEm.AddMilliseconds(10)),
            mensagem);
    }

    [Fact]
    public void Contrato_DeveManterCampoAusenteComoNulo()
    {
        var mensagem = JsonSerializer.Deserialize<CalculoSolicitado>("""{"primeiraParcela":2}""", JsonSerializerOptions.Web);

        Assert.Null(mensagem!.SegundaParcela);
    }
}
