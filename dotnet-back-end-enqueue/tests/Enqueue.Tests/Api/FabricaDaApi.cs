using Enqueue.Api.Common;
using Enqueue.Application.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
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