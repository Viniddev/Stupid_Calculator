using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WebSocket.Domain.ViewModel.Request;

namespace WebSocket.Tests.Api;

public class ConfiguracaoDoProcessamentoTests
{
    [Theory]
    [InlineData("-00:00:01")]
    [InlineData("00:00:10.001")]
    public void Inicializacao_DeveFalhar_QuandoOAtrasoDoProcessamentoEstiverForaDoIntervalo(string atraso)
    {
        using var fabrica = new FabricaDaApi { AtrasoDoProcessamento = atraso };

        Assert.Throws<OptionsValidationException>(() => fabrica.CreateClient());
    }

    [Theory]
    [InlineData("-00:00:01")]
    [InlineData("00:00:10.001")]
    public void Inicializacao_DeveFalhar_QuandoOAtrasoNaFilaEstiverForaDoIntervalo(string atraso)
    {
        using var fabrica = new FabricaDaApi { AtrasoNaFila = atraso };

        Assert.Throws<OptionsValidationException>(() => fabrica.CreateClient());
    }

    [Theory]
    [InlineData("00:00:00", 0)]
    [InlineData("00:00:10", 10_000)]
    public void Inicializacao_DeveAceitarOsAtrasos_QuandoEstiveremNosLimites(string atraso, int milissegundos)
    {
        using var fabrica = new FabricaDaApi { AtrasoNaFila = atraso, AtrasoDoProcessamento = atraso };

        var opcoes = fabrica.Services.GetRequiredService<IOptions<OpcoesDoProcessamento>>().Value;

        var esperado = TimeSpan.FromMilliseconds(milissegundos);
        Assert.Equal((esperado, esperado), (opcoes.AtrasoNaFila, opcoes.AtrasoDoProcessamento));
    }
}
