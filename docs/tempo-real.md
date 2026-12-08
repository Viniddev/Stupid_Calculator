# Tempo real (SignalR)

## Estratégia: o hub envia o histórico na entrada

A soma termina em milissegundos, quase sempre antes de o front conseguir entrar no grupo. Por isso o hub entrega o que já aconteceu.

1. O front faz `POST /api/v1/agendar-calculo` e recebe `calculoId` e o status `Queued`.
2. O front conecta em `/hubs/calculos` (API de notificação) e chama `EntrarNoCalculo(calculoId)`.
3. O hub **primeiro** adiciona a conexão ao grupo e **depois** envia o histórico só para ela.
4. O front junta o que recebe por status: não duplica e não regride.

Essa ordem garante que nada se perde. Um estado pode chegar duas vezes, e o passo 4 resolve.

Ao reconectar, o front chama `EntrarNoCalculo` de novo, porque a conexão nova não está no grupo.

## Evento `StatusAtualizado`

```json
{
  "calculoId": "3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11",
  "status": "Completed",
  "ocorridoEm": "2026-12-07T12:00:00.100Z",
  "soma": 5,
  "motivo": null
}
```

`soma` só vem em `Completed`; `motivo` (mensagem genérica) só em `Failed`.

`Requested` e `Queued` acontecem na API de enfileiramento, que não tem SignalR. A API de notificação os registra a partir dos horários da mensagem.

## Onde cada coisa vive

| Item | Local |
|---|---|
| `CalculoHub`, `LimiteDeChamadasDoHub` | `WebSocket.Api/Hubs/` |
| Validação do `Origin` do hub | `WebSocket.Api/Common/AppExtensions.cs` |
| `AtualizarHistoricoENotificarHandler` (grava, depois avisa) | `WebSocket.Application/UseCases/ProcessarCalculo/` |
| `calculoHub.ts` | `react-front-end-stupid-calculator/services/` |
| `INotificadorDeCalculo` | `WebSocket.Domain/Interfaces/` |
| `NotificadorSignalR<THub>` | `WebSocket.Infrastructure/TempoReal/` |
| `ArmazenamentoDeCalculosEmMemoria` | `WebSocket.Infrastructure/Armazenamento/` |

O notificador é genérico sobre o hub para a `Infrastructure` não referenciar a `Api`.

## Limites

- Só WebSockets, sem credenciais (`withCredentials: false`); o `Origin` precisa ser o do front, porque o CORS não protege o websocket.
- Um cálculo por conexão: `EntrarNoCalculo` com o mesmo id reenvia o histórico; com outro id é recusado.
- Até 10 chamadas por conexão (depois disso a conexão é derrubada) e mensagens de até 1 KB.
- O histórico é gravado antes de o grupo ser avisado, num handler só, para nenhum status se perder.
- Histórico em memória, com validade de 10 minutos e no máximo 1.000 cálculos.
- Reiniciar a API de notificação apaga o histórico.
- Uma única instância. Escalar exigiria backplane e armazenamento compartilhado.
