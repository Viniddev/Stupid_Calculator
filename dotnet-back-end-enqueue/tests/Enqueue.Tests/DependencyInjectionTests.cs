using Enqueue.Application;
using Enqueue.Application.Interfaces;
using Enqueue.Application.Interfaces.Mediator;
using Enqueue.Domain.ViewModel.Request;
using Enqueue.Infrastructure;
using Enqueue.Infrastructure.Mensageria;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Enqueue.Tests;

public class DependencyInjectionTests
{
    private static readonly Dictionary<string, string?> ConfiguracaoValida = new()
    {
        ["RabbitMq:Host"] = "localhost",
        ["RabbitMq:Porta"] = "5672",
        ["RabbitMq:Usuario"] = "usuario-de-teste",
        ["RabbitMq:Senha"] = "senha-de-teste",
    };

    private static ServiceProvider CriarProvedor(Dictionary<string, string?> valores)
    {
        var configuracao = new ConfigurationBuilder().AddInMemoryCollection(valores).Build();

        return new ServiceCollection().AddLogging().AddInfrastructure(configuracao).BuildServiceProvider();
    }

    private static Dictionary<string, string?> ConfiguracaoCom(string chave, string? valor) =>
        new(ConfiguracaoValida) { [chave] = valor };

    [Fact]
    public void AddApplication_DeveRegistrarOMediatorPorEscopo()
    {
        var services = new ServiceCollection().AddApplication();

        var registro = Assert.Single(services, servico => servico.ServiceType == typeof(IMediator));
        Assert.Equal(ServiceLifetime.Scoped, registro.Lifetime);
    }

    [Fact]
    public void AddInfrastructure_DeveRegistrarORelogioDoSistema()
    {
        using var provedor = CriarProvedor(ConfiguracaoValida);

        Assert.Same(TimeProvider.System, provedor.GetRequiredService<TimeProvider>());
    }

    [Fact]
    public async Task AddInfrastructure_DeveRegistrarOPublicadorDoRabbitMq()
    {
        await using var provedor = CriarProvedor(ConfiguracaoValida);

        Assert.IsType<PublicadorRabbitMq>(provedor.GetRequiredService<IPublicadorDeMensagem>());
    }

    [Fact]
    public void AddInfrastructure_DeveLerAsOpcoesDaSecaoRabbitMq()
    {
        using var provedor = CriarProvedor(ConfiguracaoValida);

        var opcoes = provedor.GetRequiredService<IOptions<OpcoesDoRabbitMq>>().Value;

        Assert.Equal("localhost", opcoes.Host);
        Assert.Equal(5672, opcoes.Porta);
        Assert.Equal("usuario-de-teste", opcoes.Usuario);
        Assert.Equal("senha-de-teste", opcoes.Senha);
    }

    [Theory]
    [InlineData("RabbitMq:Host", null)]
    [InlineData("RabbitMq:Host", " ")]
    [InlineData("RabbitMq:Usuario", null)]
    [InlineData("RabbitMq:Senha", null)]
    [InlineData("RabbitMq:Senha", "")]
    [InlineData("RabbitMq:Porta", null)]
    [InlineData("RabbitMq:Porta", "0")]
    [InlineData("RabbitMq:Porta", "65536")]
    public void AddInfrastructure_DeveRecusarAsOpcoes_QuandoAConfiguracaoForInvalida(string chave, string? valor)
    {
        using var provedor = CriarProvedor(ConfiguracaoCom(chave, valor));

        Assert.Throws<OptionsValidationException>(
            () => provedor.GetRequiredService<IOptions<OpcoesDoRabbitMq>>().Value);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("65535")]
    public void AddInfrastructure_DeveAceitarAPorta_QuandoEstiverNosLimites(string porta)
    {
        using var provedor = CriarProvedor(ConfiguracaoCom("RabbitMq:Porta", porta));

        Assert.Equal(int.Parse(porta), provedor.GetRequiredService<IOptions<OpcoesDoRabbitMq>>().Value.Porta);
    }

    [Fact]
    public void AddInfrastructure_NaoDeveExporASenha_QuandoAValidacaoFalhar()
    {
        using var provedor = CriarProvedor(ConfiguracaoCom("RabbitMq:Host", null));

        var excecao = Assert.Throws<OptionsValidationException>(
            () => provedor.GetRequiredService<IOptions<OpcoesDoRabbitMq>>().Value);

        Assert.DoesNotContain("senha-de-teste", excecao.Message);
    }
}
