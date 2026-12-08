using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WebSocket.Domain.Interfaces;
using WebSocket.Domain.ViewModel.Request;
using WebSocket.Infrastructure.Armazenamento;
using WebSocket.Infrastructure.Interfaces;
using WebSocket.Infrastructure.Mensageria;

namespace WebSocket.Infrastructure;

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
        service.AddSingleton<IArmazenamentoDeCalculos, ArmazenamentoDeCalculosEmMemoria>();
        service.AddSingleton<IProcessadorDeMensagem, ProcessadorDeCalculoSolicitado>();
        service.AddHostedService<ConsumidorDeCalculoSolicitado>();

        return service;
    }
}
