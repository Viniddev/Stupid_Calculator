using Microsoft.AspNetCore.SignalR;
using NSubstitute;
using WebSocket.Api.Hubs;
using WebSocket.Domain.ViewModel.Response;
using WebSocket.Infrastructure.TempoReal;

namespace WebSocket.Tests.Infrastructure.TempoReal;

public class NotificadorSignalRTests
{
    private static readonly Guid CalculoId = Guid.Parse("3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11");

    [Fact]
    public async Task NotificarAsync_DeveEnviarStatusAtualizadoSoParaOGrupoDoCalculo()
    {
        var contextoDoHub = Substitute.For<IHubContext<CalculoHub>>();
        var grupo = Substitute.For<IClientProxy>();
        contextoDoHub.Clients.Group(CalculoId.ToString()).Returns(grupo);
        var status = new StatusDoCalculoResponse(CalculoId, "Completed", DateTimeOffset.UnixEpoch, 9, null);

        await new NotificadorSignalR<CalculoHub>(contextoDoHub).NotificarAsync(status, CancellationToken.None);

        await grupo.Received(1).SendCoreAsync(
            "StatusAtualizado",
            Arg.Is<object?[]>(argumentos => argumentos.Length == 1 && Equals(argumentos[0], status)),
            Arg.Any<CancellationToken>());
    }
}
