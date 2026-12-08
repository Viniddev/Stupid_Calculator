using Enqueue.Application.Interfaces.Mediator;

namespace Enqueue.Tests.Application.Mediator;

public record PedidoDeExemplo(string Texto) : IRequest<string>;