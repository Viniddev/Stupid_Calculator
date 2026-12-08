using WebSocket.Domain.Interfaces;
using WebSocket.Domain.ValueObjects;

namespace WebSocket.Infrastructure.Armazenamento;

// Histórico só em memória (docs/tempo-real.md): validade e limite evitam que a API cresça sem controle.
public class ArmazenamentoDeCalculosEmMemoria(TimeProvider relogio) : IArmazenamentoDeCalculos
{
    public static readonly TimeSpan Validade = TimeSpan.FromMinutes(10);
    public const int LimiteDeCalculos = 1_000;

    private readonly Lock _trava = new();
    private readonly Dictionary<Guid, EntradaDoHistorico> _entradas = [];

    public void Registrar(Guid calculoId, RegistroDeStatus registro)
    {
        lock (_trava)
        {
            var agora = relogio.GetUtcNow();
            RemoverExpirados(agora);

            if (!_entradas.TryGetValue(calculoId, out var entrada))
            {
                RemoverMaisAntigoSeCheio();
                entrada = new EntradaDoHistorico(agora);
                _entradas[calculoId] = entrada;
            }

            // Reentrega da fila repete estados: um registro por status basta para o front.
            if (entrada.Registros.All(existente => existente.Status != registro.Status))
            {
                entrada.Registros.Add(registro);
            }
        }
    }

    public IReadOnlyList<RegistroDeStatus> ObterHistorico(Guid calculoId)
    {
        lock (_trava)
        {
            RemoverExpirados(relogio.GetUtcNow());

            return _entradas.TryGetValue(calculoId, out var entrada) ? entrada.Registros.ToList() : [];
        }
    }

    private void RemoverExpirados(DateTimeOffset agora)
    {
        foreach (var (calculoId, entrada) in _entradas.Where(par => agora - par.Value.CriadoEm >= Validade).ToList())
        {
            _entradas.Remove(calculoId);
        }
    }

    private void RemoverMaisAntigoSeCheio()
    {
        if (_entradas.Count < LimiteDeCalculos)
        {
            return;
        }

        var maisAntigo = _entradas.MinBy(par => par.Value.CriadoEm).Key;
        _entradas.Remove(maisAntigo);
    }
}
