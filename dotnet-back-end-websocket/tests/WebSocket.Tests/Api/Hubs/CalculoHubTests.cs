using Microsoft.AspNetCore.SignalR;
using NSubstitute;
using WebSocket.Api.Hubs;
using WebSocket.Application.Interfaces.Mediator;
using WebSocket.Application.UseCases.ObterHistoricoDoCalculo;
using WebSocket.Domain.ViewModel.Response;

namespace WebSocket.Tests.Api.Hubs;

public class CalculoHubTests
{
    private const string ConexaoId = "conexao-1";
    private static readonly Guid CalculoId = Guid.Parse("3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11");

    private readonly IMediator _mediador = Substitute.For<IMediator>();
    private readonly IGroupManager _grupos = Substitute.For<IGroupManager>();
    private readonly ISingleClientProxy _quemChamou = Substitute.For<ISingleClientProxy>();
    private readonly Dictionary<object, object?> _itensDaConexao = [];
    private readonly List<string> _ordem = [];
    private readonly CalculoHub _hub;

    public CalculoHubTests()
    {
        var contexto = Substitute.For<HubCallerContext>();
        contexto.ConnectionId.Returns(ConexaoId);
        contexto.Items.Returns(_itensDaConexao);

        var clientes = Substitute.For<IHubCallerClients>();
        clientes.Caller.Returns(_quemChamou);

        _grupos
            .When(grupos => grupos.AddToGroupAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>()))
            .Do(_ => _ordem.Add("entrou no grupo"));
        _mediador
            .Send(Arg.Any<ObterHistoricoDoCalculoQuery>(), Arg.Any<CancellationToken>())
            .Returns(_ =>
            {
                _ordem.Add("leu o histórico");
                return Task.FromResult<IReadOnlyList<StatusDoCalculoResponse>>(
                [
                    new(CalculoId, "Requested", DateTimeOffset.UnixEpoch, null, null),
                    new(CalculoId, "Queued", DateTimeOffset.UnixEpoch, null, null),
                ]);
            });

        _hub = new CalculoHub(_mediador) { Context = contexto, Groups = _grupos, Clients = clientes };
    }

    [Fact]
    public async Task EntrarNoCalculo_DeveColocarAConexaoNoGrupoDoCalculo()
    {
        await _hub.EntrarNoCalculo(CalculoId.ToString());

        await _grupos.Received(1).AddToGroupAsync(ConexaoId, CalculoId.ToString(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task EntrarNoCalculo_DeveEntrarNoGrupoAntesDeLerOHistorico()
    {
        await _hub.EntrarNoCalculo(CalculoId.ToString());

        Assert.Equal(["entrou no grupo", "leu o histórico"], _ordem);
    }

    [Fact]
    public async Task EntrarNoCalculo_DeveEnviarOHistoricoSoParaQuemChamou()
    {
        await _hub.EntrarNoCalculo(CalculoId.ToString());

        await _quemChamou.Received(2).SendCoreAsync("StatusAtualizado", Arg.Any<object?[]>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("")]
    [InlineData("nao-e-guid")]
    [InlineData("<script>")]
    public async Task EntrarNoCalculo_DeveRecusarSemEntrarNoGrupo_QuandoOIdNaoForGuid(string calculoId)
    {
        var excecao = await Assert.ThrowsAsync<HubException>(() => _hub.EntrarNoCalculo(calculoId));

        Assert.Equal("calculoId inválido.", excecao.Message);
        await _grupos.DidNotReceiveWithAnyArgs().AddToGroupAsync(default!, default!, default);
    }

    [Fact]
    public async Task EntrarNoCalculo_DeveAceitarDeNovo_QuandoForOMesmoCalculoNaMesmaConexao()
    {
        await _hub.EntrarNoCalculo(CalculoId.ToString());

        await _hub.EntrarNoCalculo(CalculoId.ToString());

        await _grupos.Received(2).AddToGroupAsync(ConexaoId, CalculoId.ToString(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task EntrarNoCalculo_DeveRecusar_QuandoAConexaoJaAcompanharOutroCalculo()
    {
        await _hub.EntrarNoCalculo(CalculoId.ToString());

        var excecao = await Assert.ThrowsAsync<HubException>(() => _hub.EntrarNoCalculo(Guid.NewGuid().ToString()));

        Assert.Equal("Esta conexão já acompanha outro cálculo.", excecao.Message);
        await _grupos.Received(1).AddToGroupAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }
}
