# 0003 — `BackgroundService` e SignalR

Data: 2026-12-07

**Decisão:** a fila é consumida por um `BackgroundService` e o front é avisado por SignalR.

**Alternativa recusada:** Hangfire. Ele executa tarefas agendadas no armazenamento dele e não escuta uma fila do RabbitMQ. Usá-lo exigiria manter o `BackgroundService` (com risco de perder o cálculo em memória num reinício) ou consultar a fila periodicamente (sem tempo real).

**Consequência:** a estratégia de entrada no grupo está em [`../tempo-real.md`](../tempo-real.md).
