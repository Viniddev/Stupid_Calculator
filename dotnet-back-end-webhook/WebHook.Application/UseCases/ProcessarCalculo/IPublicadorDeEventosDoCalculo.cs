using WebHook.Domain.Entities;

namespace WebHook.Application.UseCases.ProcessarCalculo;

public interface IPublicadorDeEventosDoCalculo
{
    Task PublicarAsync(Calculo calculo, CancellationToken cancellationToken);
}
