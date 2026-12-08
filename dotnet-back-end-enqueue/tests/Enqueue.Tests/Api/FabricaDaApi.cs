using Enqueue.Api.Common;
using Enqueue.Application.Interfaces;
using Enqueue.Domain.ViewModel.Request;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Enqueue.Tests.Api;

public class FabricaDaApi : WebApplicationFactory<ManipuladorDeExcecoes>
{
    public string Ambiente { get; init; } = "Development";
    public string? FrontEndUrl { get; init; }
    public int RequisicoesPorMinuto { get; init; } = 100;
    public IPublicadorDeMensagem? Publicador { get; init; }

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
            }));
        builder.ConfigureTestServices(services =>
        {
            services.AddControllers().AddApplicationPart(typeof(ControllerDeTeste).Assembly);
            services.PostConfigure<OpcoesDaApi>(opcoes =>
            {
                opcoes.RequisicoesPorMinuto = RequisicoesPorMinuto;
                opcoes.FrontEndUrl = FrontEndUrl ?? opcoes.FrontEndUrl;
            });

            if (Publicador is not null)
            {
                services.AddSingleton(Publicador);
            }
        });
    }
}