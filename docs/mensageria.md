# Mensageria

Cliente: `RabbitMQ.Client` (oficial).

## Topologia

| Item | Nome | Configuração |
|---|---|---|
| Fila principal | `calculos.solicitados` | durável, `x-dead-letter-exchange: calculos.dlx` |
| Exchange de mortas | `calculos.dlx` | `fanout`, durável |
| Fila de mortas | `calculos.solicitados.mortos` | durável |

As duas APIs declaram a topologia com **argumentos idênticos**. Declaração divergente faz o broker recusar com `PRECONDITION_FAILED`.

## Publicação (API de enfileiramento)

- Mensagem persistente, com publisher confirms.
- Só responde `202` depois da confirmação. Sem ela, responde `503`.

## Consumo (API de notificação)

- `ConsumidorDeCalculoSolicitado : BackgroundService`, em `Infrastructure/Mensageria/`.
- `autoAck: false`, prefetch 1.
- O consumidor só desserializa e envia `ProcessarCalculoCommand` pelo mediator.
- Se o RabbitMQ não estiver pronto na subida, tenta de novo com intervalo crescente.

| Situação | Ação |
|---|---|
| Soma calculada | `Completed`, ack |
| Estouro de inteiro (falha esperada) | `Failed`, ack |
| Erro inesperado | Tenta notificar `Failed`, nack sem reenfileirar |
| Mensagem ilegível ou inválida | nack sem reenfileirar |

Reentrega é segura: a soma é idempotente e o front ignora estados repetidos.

## Contrato

Cada back tem a sua cópia em `Application/Contratos/CalculoSolicitado.cs`.

```json
{
  "calculoId": "3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11",
  "primeiraParcela": 2,
  "segundaParcela": 3,
  "solicitadoEm": "2026-12-07T12:00:00Z",
  "enfileiradoEm": "2026-12-07T12:00:00.010Z"
}
```

`enfileiradoEm` é gravado no momento da publicação.

**O compilador não detecta divergência entre as cópias.** Toda mudança de contrato altera os dois backs na mesma demanda, e cada back tem um teste que serializa ou desserializa exatamente o JSON acima.
