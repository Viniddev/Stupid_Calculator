namespace WebSocket.Domain.Constantes;

public static class ConstantesDaApi
{
    public const string CorsPolicyName = "front";
    public const long TamanhoMaximoDoCorpo = 4 * 1024;
    public static readonly TimeSpan AtrasoMaximoDoProcessamento = TimeSpan.FromSeconds(10);
}
