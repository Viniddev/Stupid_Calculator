namespace WebSocket.Domain.Constantes;

// Rota, método e evento são usados pelo front (services/calculoHub.ts): mudou aqui, muda lá.
public static class ConstantesDoHub
{
    public const string Rota = "/hubs/calculos";
    public const string EventoStatusAtualizado = "StatusAtualizado";
    public const string ChaveDoCalculoDaConexao = "calculoId";
    public const string ChaveDeChamadasDaConexao = "chamadas";
    public const int LimiteDeChamadasPorConexao = 10;
    public const long TamanhoMaximoDaMensagem = 1024;
}
