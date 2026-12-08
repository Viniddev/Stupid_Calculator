using WebHook.Domain.Entities;

namespace WebHook.Domain.ValueObjects;

public record RegistroDeStatus(StatusDoCalculo Status, DateTimeOffset OcorridoEm, int? Soma, string? Motivo);
