using Enqueue.Api.Extensions;
using Enqueue.Application;
using Enqueue.Domain.Constantes;
using Enqueue.Domain.ViewModel.Request;
using Enqueue.Domain.ViewModel.Response;
using Enqueue.Infrastructure;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using System.Threading.RateLimiting;

namespace Enqueue.Api.Common;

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
    }

    public static void AddIntegration(this WebApplicationBuilder builder)
    {
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddApplication();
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
                        .WithHeaders("Content-Type")));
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