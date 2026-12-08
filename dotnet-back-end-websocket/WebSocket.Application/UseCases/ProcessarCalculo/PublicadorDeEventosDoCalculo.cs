using WebSocket.Application.Interfaces.Mediator;
using WebSocket.Domain.Entities;

namespace WebSocket.Application.UseCases.ProcessarCalculo;

public class PublicadorDeEventosDoCalculo(IMediator mediador) : IPublicadorDeEventosDoCalculo
{
    public async Task PublicarAsync(Calculo calculo, CancellationToken cancellationToken)
    {
        foreach (var evento in calculo.RetirarEventos())
        {
            await mediador.Publish(evento, cancellationToken);
        }
    }
}
