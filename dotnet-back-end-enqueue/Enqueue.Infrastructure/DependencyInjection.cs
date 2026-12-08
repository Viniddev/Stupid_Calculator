using Enqueue.Application.Interfaces;
using Enqueue.Infrastructure.Mensageria;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Enqueue.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection service)
    {
        service.TryAddSingleton(TimeProvider.System);
        service.AddSingleton<IPublicadorDeMensagem, PublicadorRabbitMq>();

        return service;
    }
}