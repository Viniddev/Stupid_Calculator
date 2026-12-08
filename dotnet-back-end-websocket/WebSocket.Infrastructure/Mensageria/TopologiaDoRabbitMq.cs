namespace WebSocket.Infrastructure.Mensageria;

// A API de enfileiramento declara a mesma topologia; qualquer divergência faz o broker recusar com PRECONDITION_FAILED.
public static class TopologiaDoRabbitMq
{
    public const string FilaPrincipal = "calculos.solicitados";
    public const string ExchangeDeMortas = "calculos.dlx";
    public const string FilaDeMortas = "calculos.solicitados.mortos";
}
