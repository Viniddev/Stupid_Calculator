using Enqueue.Application.Contratos;

namespace Enqueue.Application.Interfaces;

public interface IPublicadorDeMensagem
{
    // Devolve true só depois de o broker confirmar; false vira 503 para o client.
    Task<bool> PublicarAsync(CalculoSolicitado mensagem, CancellationToken cancellationToken);
}