using Microsoft.AspNetCore.Http.Connections;
using Microsoft.Extensions.Options;
using WebSocket.Api.Hubs;
using WebSocket.Domain.Constantes;
using WebSocket.Domain.ViewModel.Request;

namespace WebSocket.Api.Common;

public static class AppExtensions
{
    public static void AddSwaggerDevExtensions(this WebApplication app)
    {
        app.UseSwagger();

        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "API de notificação v1");
            c.RoutePrefix = string.Empty;
        });
    }

    public static void AddAppSecurity(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseCors(ConstantesDaApi.CorsPolicyName);
        app.UseRateLimiter();
        app.UseValidacaoDeOrigemDoHub();
        app.MapControllers();
        app.MapHub<CalculoHub>(
            ConstantesDoHub.Rota,
            opcoes => opcoes.Transports = HttpTransportType.WebSockets);
    }

    // O CORS não se aplica ao websocket: sem esta checagem, qualquer site aberto no navegador conectaria no hub.
    private static void UseValidacaoDeOrigemDoHub(this WebApplication app)
    {
        var origemDoFront = app.Services.GetRequiredService<IOptions<OpcoesDaApi>>().Value.FrontEndUrl.TrimEnd('/');

        app.UseWhen(
            contexto => contexto.Request.Path.StartsWithSegments(ConstantesDoHub.Rota),
            hub => hub.Use(async (contexto, proximo) =>
            {
                if (!string.Equals(contexto.Request.Headers.Origin, origemDoFront, StringComparison.OrdinalIgnoreCase))
                {
                    contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return;
                }

                await proximo(contexto);
            }));
    }
}
