using WebSocket.Application.Interfaces.Mediator;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace WebSocket.Application.Mediator;

public static class RegistroDoMediator
{
    private static readonly Type[] ContratosDescobertos =
    [
        typeof(IRequestHandler<,>),
        typeof(INotificationHandler<>),
        typeof(IValidator<>),
    ];

    public static IServiceCollection AddMediator(this IServiceCollection services, params Assembly[] assemblies)
    {
        services.AddScoped<IMediator, Mediador>();
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidacaoBehavior<,>));

        var registros =
            from assembly in assemblies
            from tipo in assembly.GetTypes()
            where tipo is { IsClass: true, IsAbstract: false, ContainsGenericParameters: false }
            from contrato in tipo.GetInterfaces()
            where contrato.IsGenericType && ContratosDescobertos.Contains(contrato.GetGenericTypeDefinition())
            select (contrato, tipo);

        foreach (var (contrato, tipo) in registros)
        {
            services.AddTransient(contrato, tipo);
        }

        return services;
    }
}