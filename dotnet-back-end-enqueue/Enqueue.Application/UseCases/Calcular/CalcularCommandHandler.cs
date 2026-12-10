using Enqueue.Application.Interfaces.Mediator;
using Enqueue.Domain.ViewModel.Response;

namespace Enqueue.Application.UseCases.Calcular;

public class CalcularCommandHandler : IRequestHandler<CalcularCommand, BaseResponse<CalcularResponse>>
{
    public async Task<BaseResponse<CalcularResponse>> Handle(CalcularCommand request, CancellationToken cancellationToken)
    {
        var response = new CalcularResponse(
            request.PrimeiraParcela,
            request.SegundaParcela,
            (request.PrimeiraParcela + request.SegundaParcela)
        );

        await Task.Delay(1, cancellationToken);

        return new BaseResponse<CalcularResponse>(response, 200);
    }
}
