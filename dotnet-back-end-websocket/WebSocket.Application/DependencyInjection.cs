using Microsoft.Extensions.DependencyInjection;
using WebSocket.Application.Mediator;
using WebSocket.Application.UseCases.ProcessarCalculo;

namespace WebSocket.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection service)
    {
        service.AddMediator(typeof(DependencyInjection).Assembly);
        service.AddTransient<IPublicadorDeEventosDoCalculo, PublicadorDeEventosDoCalculo>();

        return service;
    }
}
