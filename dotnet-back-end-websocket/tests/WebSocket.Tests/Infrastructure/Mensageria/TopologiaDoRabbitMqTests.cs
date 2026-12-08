using WebHook.Infrastructure.Mensageria;

namespace WebHook.Tests.Infrastructure.Mensageria;

public class TopologiaDoRabbitMqTests
{
    [Fact]
    public void Topologia_DeveUsarOsNomesDocumentadosEDeclaradosPelaApiDeEnfileiramento()
    {
        Assert.Equal(
            ("calculos.solicitados", "calculos.dlx", "calculos.solicitados.mortos"),
            (TopologiaDoRabbitMq.FilaPrincipal, TopologiaDoRabbitMq.ExchangeDeMortas, TopologiaDoRabbitMq.FilaDeMortas));
    }
}
