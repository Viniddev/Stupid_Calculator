namespace WebSocket.Domain.Constantes;

// Mensagens de HubException sempre chegam ao client, mesmo com erros detalhados desligados: nada de detalhe interno.
public static class MensagensDoHub
{
    public const string CalculoIdInvalido = "calculoId inválido.";
    public const string OutroCalculoNaConexao = "Esta conexão já acompanha outro cálculo.";
    public const string LimiteDeChamadasExcedido = "Limite de chamadas excedido.";
}
