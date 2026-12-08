using Enqueue.Application.Interfaces;
using Enqueue.Domain.ViewModel.Request;
using Enqueue.Infrastructure.Interfaces;
using Enqueue.Infrastructure.Mensageria;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Enqueue.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection service, IConfiguration configuration)
    {
        service.AddOptions<OpcoesDoRabbitMq>()
            .Bind(configuration.GetSection("RabbitMq"))
            .Validate(opcoes => !string.IsNullOrWhiteSpace(opcoes.Host), "RabbitMq:Host é obrigatório.")
            .Validate(
                opcoes => opcoes.Porta is > 0 and <= 65535,
                "RabbitMq:Porta precisa estar entre 1 e 65535.")
            .Validate(
                opcoes => !string.IsNullOrWhiteSpace(opcoes.Usuario) && !string.IsNullOrWhiteSpace(opcoes.Senha),
                "RabbitMq:Usuario e RabbitMq:Senha são obrigatórios (user-secrets ou variável de ambiente).")
            .ValidateOnStart();

        service.TryAddSingleton(TimeProvider.System);
        service.AddSingleton<IProvedorDoPublicadorAmqp, ProvedorDoPublicadorAmqp>();
        service.AddSingleton<IPublicadorDeMensagem, PublicadorRabbitMq>();

        return service;
    }
}
