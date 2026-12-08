using Enqueue.Application.Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace Enqueue.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection service)
    {
        service.AddMediator(typeof(DependencyInjection).Assembly);

        return service;
    }
}