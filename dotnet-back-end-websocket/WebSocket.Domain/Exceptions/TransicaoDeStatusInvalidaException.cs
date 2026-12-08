using WebHook.Domain.Entities;

namespace WebHook.Domain.Exceptions;

public class TransicaoDeStatusInvalidaException(StatusDoCalculo atual, StatusDoCalculo novo)
    : InvalidOperationException($"O cálculo não pode passar de {atual} para {novo}.");
