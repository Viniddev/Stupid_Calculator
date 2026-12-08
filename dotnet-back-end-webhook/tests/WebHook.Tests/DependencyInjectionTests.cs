using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using WebHook.Application;
using WebHook.Application.Interfaces.Mediator;
using WebHook.Application.UseCases.ProcessarCalculo;
using WebHook.Domain.Interfaces;
using WebHook.Domain.ViewModel.Request;
using WebHook.Infrastructure;
using WebHook.Infrastructure.Armazenamento;
using WebHook.Infrastructure.Interfaces;
using WebHook.Infrastructure.Mensageria;

namespace WebHook.Tests;

public class DependencyInjectionTests
{
    private static readonly Dictionary<string, string?> ConfiguracaoValida = new()
    {
        ["RabbitMq:Host"] = "localhost",
        ["RabbitMq:Porta"] = "5672",
        ["RabbitMq:Usuario"] = "usuario-de-teste",
        ["RabbitMq:Senha"] = "senha-de-teste",
    };

    private static IServiceCollection CriarServicos(Dictionary<string, string?> valores)
    {
        var configuracao = new ConfigurationBuilder().AddInMemoryCollection(valores).Build();

        return new ServiceCollection().AddLogging().AddInfrastructure(configuracao);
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
    public void AddApplication_DeveRegistrarOPublicadorDeEventos()
    {
        var services = new ServiceCollection().AddApplication();

        Assert.Contains(services, servico =>
            servico.ServiceType == typeof(IPublicadorDeEventosDoCalculo)
            && servico.ImplementationType == typeof(PublicadorDeEventosDoCalculo));
    }

    [Fact]
    public void AddInfrastructure_DeveRegistrarORelogioDoSistema()
    {
        using var provedor = CriarServicos(ConfiguracaoValida).BuildServiceProvider();

        Assert.Same(TimeProvider.System, provedor.GetRequiredService<TimeProvider>());
    }

    [Fact]
    public void AddInfrastructure_DeveRegistrarOArmazenamentoComoSingleton()
    {
        using var provedor = CriarServicos(ConfiguracaoValida).BuildServiceProvider();

        var armazenamento = provedor.GetRequiredService<IArmazenamentoDeCalculos>();

        Assert.IsType<ArmazenamentoDeCalculosEmMemoria>(armazenamento);
        Assert.Same(armazenamento, provedor.GetRequiredService<IArmazenamentoDeCalculos>());
    }

    [Fact]
    public void AddInfrastructure_DeveRegistrarOProcessadorDeMensagem()
    {
        using var provedor = CriarServicos(ConfiguracaoValida).BuildServiceProvider();

        Assert.IsType<ProcessadorDeCalculoSolicitado>(provedor.GetRequiredService<IProcessadorDeMensagem>());
    }

    [Fact]
    public void AddInfrastructure_DeveRegistrarOConsumidorDaFila()
    {
        var services = CriarServicos(ConfiguracaoValida);

        Assert.Contains(services, servico =>
            servico.ServiceType == typeof(IHostedService)
            && servico.ImplementationType == typeof(ConsumidorDeCalculoSolicitado));
    }

    [Theory]
    [InlineData("RabbitMq:Host", null)]
    [InlineData("RabbitMq:Usuario", null)]
    [InlineData("RabbitMq:Senha", "")]
    [InlineData("RabbitMq:Porta", "0")]
    [InlineData("RabbitMq:Porta", "65536")]
    public void AddInfrastructure_DeveRecusarAsOpcoes_QuandoAConfiguracaoForInvalida(string chave, string? valor)
    {
        using var provedor = CriarServicos(ConfiguracaoCom(chave, valor)).BuildServiceProvider();

        Assert.Throws<OptionsValidationException>(
            () => provedor.GetRequiredService<IOptions<OpcoesDoRabbitMq>>().Value);
    }

    [Fact]
    public void AddInfrastructure_NaoDeveExporASenha_QuandoAValidacaoFalhar()
    {
        using var provedor = CriarServicos(ConfiguracaoCom("RabbitMq:Host", null)).BuildServiceProvider();

        var excecao = Assert.Throws<OptionsValidationException>(
            () => provedor.GetRequiredService<IOptions<OpcoesDoRabbitMq>>().Value);

        Assert.DoesNotContain("senha-de-teste", excecao.Message);
    }
}
