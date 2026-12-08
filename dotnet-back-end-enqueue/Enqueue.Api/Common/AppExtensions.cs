using Enqueue.Domain.Constantes;

namespace Enqueue.Api.Common;

public static class AppExtensions
{
    public static void AddSwaggerDevExtensions(this WebApplication app)
    {
        app.UseSwagger();

        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "API de enfileiramento v1");
            c.RoutePrefix = string.Empty;
        });
    }

    public static void AddAppSecurity(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseCors(ConstantesDaApi.CorsPolicyName);
        app.UseRateLimiter();
        app.MapControllers();
    }
}