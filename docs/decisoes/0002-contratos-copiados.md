# 0002 — Contratos copiados em cada back

Data: 2026-12-07

**Decisão:** não há projeto compartilhado. Cada back tem a sua cópia dos contratos de mensagem e do mediator.

**Motivo:** cada back sobe no próprio container, com contexto de build independente.

**Consequência:** o compilador não detecta divergência. A proteção é o teste de contrato descrito em [`../mensageria.md`](../mensageria.md).
