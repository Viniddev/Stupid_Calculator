using Enqueue.Application.Contratos;
using Enqueue.Application.Interfaces;

namespace Enqueue.Infrastructure.Mensageria;

public class PublicadorRabbitMq : IPublicadorDeMensagem
{
    // TODO: publicar conforme docs/mensageria.md (fila durável, mensagem persistente, publisher confirms).
    // Lança em vez de devolver true para a API nunca responder "Queued" sem ter enfileirado.
    public Task<bool> PublicarAsync(CalculoSolicitado mensagem, CancellationToken cancellationToken)
    {
        return Task.FromResult(false);
    }
}