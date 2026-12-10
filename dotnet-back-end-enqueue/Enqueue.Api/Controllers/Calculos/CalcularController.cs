using Enqueue.Api.Extensions;
using Enqueue.Application.Interfaces.Mediator;
using Enqueue.Application.UseCases.Calcular;
using Enqueue.Domain.ViewModel.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Enqueue.Api.Controllers.Calculos;

[ApiController]
[AllowAnonymous]
[Route("api/v1/calcular")]
public class CalcularController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [Produces("application/json")]
    [ProducesResponseType(typeof(BaseResponse<AgendarCalculoResponse>), StatusCodes.Status202Accepted)]
    public async Task<IActionResult> Calcular(
        [FromBody] CalcularCommand calcularCommand,
        CancellationToken cancellationToken
    )
    {
        var response = await mediator.Send(calcularCommand, cancellationToken);

        return response.ToActionResult();
    }
}
