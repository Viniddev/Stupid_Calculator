using Enqueue.Api.Extensions;
using Enqueue.Application.Interfaces.Mediator;
using Enqueue.Application.UseCases.AgendarCalculo;
using Enqueue.Domain.ViewModel.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Enqueue.Api.Controllers.Calculos;

[ApiController]
[AllowAnonymous]
[Route("api/v1/agendar-calculo")]
public class AgendaCalculoController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [Produces("application/json")]
    [ProducesResponseType(typeof(BaseResponse<AgendarCalculoResponse>), StatusCodes.Status202Accepted)]
    public async Task<IActionResult> AgendarAsync(
        [FromBody] AgendarCalculoCommand command,
        CancellationToken cancellationToken)
    {
        var response = await mediator.Send(command, cancellationToken);

        return response.ToActionResult();
    }
}