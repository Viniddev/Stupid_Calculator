using WebSocket.Application.Interfaces.Mediator;

namespace WebSocket.Tests.Application.Mediator;

public record PedidoDeExemplo(string Texto) : IRequest<string>;