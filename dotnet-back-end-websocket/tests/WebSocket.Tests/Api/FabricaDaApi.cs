using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WebSocket.Api.Common;
using WebSocket.Domain.ViewModel.Request;
using WebSocket.Infrastructure.Mensageria;

namespace WebSocket.Tests.Api;

public class FabricaDaApi : WebApplicationFactory<ManipuladorDeExcecoes>
{
    public string Ambiente { get; init; } = "Development";
    public string? FrontEndUrl { get; init; }
    public int RequisicoesPorMinuto { get; init; } = 100;
    public string AtrasoNaFila { get; init; } = "00:00:00";
    public string AtrasoDoProcessamento { get; init; } = "00:00:00";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Ambiente);
        // Sobrescreve os user-secrets reais, carregados em Development, para nenhum teste usar as credenciais do broker local.
        builder.ConfigureAppConfiguration((_, configuracao) => configuracao.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["RabbitMq:Host"] = "localhost",
                ["RabbitMq:Porta"] = "5672",
                ["RabbitMq:Usuario"] = "usuario-de-teste",
                ["RabbitMq:Senha"] = "senha-de-teste",
                ["Processamento:AtrasoNaFila"] = AtrasoNaFila,
                ["Processamento:AtrasoDoProcessamento"] = AtrasoDoProcessamento,
            }));
        builder.ConfigureTestServices(services =>
        {
            var consumidor = services.Single(servico =>
                servico.ServiceType == typeof(IHostedService)
                && servico.ImplementationType == typeof(ConsumidorDeCalculoSolicitado));
            services.Remove(consumidor);

            services.AddControllers().AddApplicationPart(typeof(ControllerDeTeste).Assembly);
            services.PostConfigure<OpcoesDaApi>(opcoes =>
            {
                opcoes.RequisicoesPorMinuto = RequisicoesPorMinuto;
                opcoes.FrontEndUrl = FrontEndUrl ?? opcoes.FrontEndUrl;
            });
        });
    }
}
