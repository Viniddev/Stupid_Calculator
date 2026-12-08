using WebSocket.Domain.Eventos;
using WebSocket.Domain.Exceptions;
using WebSocket.Domain.Interfaces;
using WebSocket.Domain.ValueObjects;

namespace WebSocket.Domain.Entities;

public class Calculo
{
    private readonly List<IEventoDeDominio> _eventos = [];

    public Guid CalculoId { get; }
    public int PrimeiraParcela { get; }
    public int SegundaParcela { get; }
    public StatusDoCalculo Status { get; private set; }
    public int? Soma { get; private set; }
    public string? Motivo { get; private set; }

    public bool Encerrado => Status is StatusDoCalculo.Completed or StatusDoCalculo.Failed;

    private Calculo(Guid calculoId, int primeiraParcela, int segundaParcela)
    {
        CalculoId = calculoId;
        PrimeiraParcela = primeiraParcela;
        SegundaParcela = segundaParcela;
    }

    // Requested e Queued acontecem na API de enfileiramento; aqui eles são registrados com os horários da mensagem.
    public static Calculo Receber(
        Guid calculoId,
        int primeiraParcela,
        int segundaParcela,
        DateTimeOffset solicitadoEm,
        DateTimeOffset enfileiradoEm)
    {
        var calculo = new Calculo(calculoId, primeiraParcela, segundaParcela);
        calculo.Registrar(StatusDoCalculo.Requested, solicitadoEm);
        calculo.AvancarPara(StatusDoCalculo.Queued, enfileiradoEm);

        return calculo;
    }

    public void IniciarProcessamento(DateTimeOffset agora) => AvancarPara(StatusDoCalculo.Processing, agora);

    public void Somar(DateTimeOffset agora)
    {
        if (Status != StatusDoCalculo.Processing)
        {
            throw new TransicaoDeStatusInvalidaException(Status, StatusDoCalculo.Completed);
        }

        var soma = (long)PrimeiraParcela + SegundaParcela;

        if (soma is < int.MinValue or > int.MaxValue)
        {
            Falhar(MotivosDeFalha.SomaForaDoLimite, agora);
            return;
        }

        Soma = (int)soma;
        AvancarPara(StatusDoCalculo.Completed, agora);
    }

    public void Falhar(string motivo, DateTimeOffset agora)
    {
        Motivo = motivo;
        AvancarPara(StatusDoCalculo.Failed, agora);
    }

    public IReadOnlyList<IEventoDeDominio> RetirarEventos()
    {
        var eventos = _eventos.ToList();
        _eventos.Clear();

        return eventos;
    }

    private void AvancarPara(StatusDoCalculo novo, DateTimeOffset ocorridoEm)
    {
        if (!PodeAvancar(Status, novo))
        {
            throw new TransicaoDeStatusInvalidaException(Status, novo);
        }

        Registrar(novo, ocorridoEm);
    }

    private void Registrar(StatusDoCalculo status, DateTimeOffset ocorridoEm)
    {
        Status = status;
        _eventos.Add(new StatusDoCalculoAlterado(CalculoId, new RegistroDeStatus(status, ocorridoEm, Soma, Motivo)));
    }

    private static bool PodeAvancar(StatusDoCalculo atual, StatusDoCalculo novo) => (atual, novo) switch
    {
        (StatusDoCalculo.Requested, StatusDoCalculo.Queued) => true,
        (StatusDoCalculo.Queued, StatusDoCalculo.Processing) => true,
        (StatusDoCalculo.Processing, StatusDoCalculo.Completed) => true,
        (StatusDoCalculo.Requested or StatusDoCalculo.Queued or StatusDoCalculo.Processing, StatusDoCalculo.Failed) => true,
        _ => false
    };
}
