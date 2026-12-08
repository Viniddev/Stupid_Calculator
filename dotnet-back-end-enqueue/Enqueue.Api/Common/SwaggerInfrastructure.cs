using Microsoft.OpenApi.Models;
using System.Reflection;

namespace Enqueue.Api.Common;

public static class SwaggerInfrastructure
{
    public static IServiceCollection AddInfrastructureSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);

            if (File.Exists(xmlPath))
                c.IncludeXmlComments(xmlPath);

            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Stupid Calculator - API de enfileiramento",
                Version = "v1"
            });
        });

        return services;
    }
}