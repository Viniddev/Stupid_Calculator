namespace WebSocket.Domain.Entities;

// Os motivos chegam ao front: precisam ser genéricos, sem detalhe interno.
public static class MotivosDeFalha
{
    public const string SomaForaDoLimite = "O resultado passou do limite suportado.";
    public const string ErroInesperado = "Não foi possível concluir o cálculo.";
}
