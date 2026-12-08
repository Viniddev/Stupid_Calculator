using WebSocket.Domain.Interfaces;
using WebSocket.Domain.ValueObjects;

namespace WebSocket.Domain.Eventos;

public record StatusDoCalculoAlterado(Guid CalculoId, RegistroDeStatus Registro) : IEventoDeDominio;
