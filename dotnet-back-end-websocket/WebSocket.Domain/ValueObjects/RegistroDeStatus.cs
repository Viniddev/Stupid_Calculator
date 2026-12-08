using WebSocket.Domain.Entities;

namespace WebSocket.Domain.ValueObjects;

public record RegistroDeStatus(StatusDoCalculo Status, DateTimeOffset OcorridoEm, int? Soma, string? Motivo);
