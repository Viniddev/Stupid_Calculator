using Microsoft.Extensions.DependencyInjection;
using WebHook.Application.Mediator;
using WebHook.Application.UseCases.ProcessarCalculo;

namespace WebHook.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection service)
    {
        service.AddMediator(typeof(DependencyInjection).Assembly);
        service.AddTransient<IPublicadorDeEventosDoCalculo, PublicadorDeEventosDoCalculo>();

        return service;
    }
}
