using WebSocket.Domain.Entities;

namespace WebSocket.Application.UseCases.ProcessarCalculo;

public interface IPublicadorDeEventosDoCalculo
{
    Task PublicarAsync(Calculo calculo, CancellationToken cancellationToken);
}
