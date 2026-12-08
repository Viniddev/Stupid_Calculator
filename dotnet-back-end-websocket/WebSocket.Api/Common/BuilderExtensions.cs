using WebSocket.Api.Extensions;
using WebSocket.Api.Hubs;
using WebSocket.Application;
using WebSocket.Domain.Constantes;
using WebSocket.Domain.Interfaces;
using WebSocket.Domain.ViewModel.Request;
using WebSocket.Domain.ViewModel.Response;
using WebSocket.Infrastructure;
using WebSocket.Infrastructure.TempoReal;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using System.Threading.RateLimiting;

namespace WebSocket.Api.Common;

public static class BuilderExtensions
{
    public static void AddConfiguration(this WebApplicationBuilder builder)
    {
        builder.Services.AddOptions<OpcoesDaApi>()
            .Bind(builder.Configuration)
            .Validate(
                opcoes => Uri.TryCreate(opcoes.FrontEndUrl, UriKind.Absolute, out _),
                "FrontEndUrl precisa ser uma URL absoluta.")
            .Validate(
                opcoes => opcoes.RequisicoesPorMinuto > 0,
                "RequisicoesPorMinuto precisa ser maior que zero.")
            .ValidateOnStart();

        builder.Services.AddOptions<OpcoesDoProcessamento>()
            .Bind(builder.Configuration.GetSection("Processamento"))
            .Validate(
                opcoes => opcoes.AtrasoNaFila >= TimeSpan.Zero
                    && opcoes.AtrasoNaFila <= ConstantesDaApi.AtrasoMaximoDoProcessamento,
                "Processamento:AtrasoNaFila precisa estar entre zero e 10 segundos.")
            .Validate(
                opcoes => opcoes.AtrasoDoProcessamento >= TimeSpan.Zero
                    && opcoes.AtrasoDoProcessamento <= ConstantesDaApi.AtrasoMaximoDoProcessamento,
                "Processamento:AtrasoDoProcessamento precisa estar entre zero e 10 segundos.")
            .ValidateOnStart();
    }

    public static void AddIntegration(this WebApplicationBuilder builder)
    {
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddApplication();
    }

    public static void AddTempoReal(this WebApplicationBuilder builder)
    {
        builder.Services.AddSignalR(opcoes =>
        {
            opcoes.EnableDetailedErrors = false;
            opcoes.MaximumReceiveMessageSize = ConstantesDoHub.TamanhoMaximoDaMensagem;
            opcoes.AddFilter<LimiteDeChamadasDoHub>();
        });
        builder.Services.AddSingleton<INotificadorDeCalculo, NotificadorSignalR<CalculoHub>>();
    }

    public static void AddDocumentation(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers()
            .ConfigureApiBehaviorOptions(options =>
                options.InvalidModelStateResponseFactory =
                    _ => ApiResult.BadRequest(MensagensDaApi.RequisicaoInvalida));
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddInfrastructureSwagger();
    }

    public static void AddCrossOrigin(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors();
        builder.Services.AddOptions<CorsOptions>()
            .Configure<IOptions<OpcoesDaApi>>((cors, opcoes) =>
                cors.AddPolicy(
                    ConstantesDaApi.CorsPolicyName,
                    policy => policy.WithOrigins(opcoes.Value.FrontEndUrl.TrimEnd('/'))
                        .WithMethods(HttpMethods.Post)
                        .WithHeaders("Content-Type", "X-Requested-With", "X-SignalR-User-Agent")));
    }

    public static void AddEndpointInfrastructure(this WebApplicationBuilder builder)
    {
        builder.WebHost.ConfigureKestrel(options =>
            options.Limits.MaxRequestBodySize = ConstantesDaApi.TamanhoMaximoDoCorpo);

        builder.Services.AddExceptionHandler<ManipuladorDeExcecoes>();
        builder.Services.AddProblemDetails();

        builder.Services.AddRateLimiter(_ => { });
        builder.Services.AddOptions<RateLimiterOptions>()
            .Configure<IOptions<OpcoesDaApi>>((limitador, opcoes) =>
            {
                limitador.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                limitador.OnRejected = (rejeicao, cancellationToken) =>
                    new ValueTask(rejeicao.HttpContext.Response.WriteAsJsonAsync(
                        new RespostaDeErro(MensagensDaApi.LimiteExcedido),
                        cancellationToken));
                limitador.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(contexto =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        contexto.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = opcoes.Value.RequisicoesPorMinuto,
                            Window = TimeSpan.FromMinutes(1)
                        }));
            });
    }
}