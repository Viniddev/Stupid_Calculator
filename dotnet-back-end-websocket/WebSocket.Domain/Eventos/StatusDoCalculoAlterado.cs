using WebHook.Domain.Interfaces;
using WebHook.Domain.ValueObjects;

namespace WebHook.Domain.Eventos;

public record StatusDoCalculoAlterado(Guid CalculoId, RegistroDeStatus Registro) : IEventoDeDominio;
