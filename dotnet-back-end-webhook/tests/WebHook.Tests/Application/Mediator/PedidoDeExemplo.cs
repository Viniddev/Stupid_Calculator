using WebHook.Application.Interfaces.Mediator;

namespace WebHook.Tests.Application.Mediator;

public record PedidoDeExemplo(string Texto) : IRequest<string>;