using Enqueue.Application;
using Enqueue.Application.Interfaces.Mediator;
using Enqueue.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Enqueue.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void AddApplication_DeveRegistrarOMediatorPorEscopo()
    {
        var services = new ServiceCollection().AddApplication();

        var registro = Assert.Single(services, servico => servico.ServiceType == typeof(IMediator));
        Assert.Equal(ServiceLifetime.Scoped, registro.Lifetime);
    }

    [Fact]
    public void AddInfrastructure_DeveRegistrarORelogioDoSistema()
    {
        var provedor = new ServiceCollection().AddInfrastructure().BuildServiceProvider();

        Assert.Same(TimeProvider.System, provedor.GetRequiredService<TimeProvider>());
    }
}