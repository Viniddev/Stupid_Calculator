# 0001 — Clean Architecture com mediator próprio

Data: 2026-12-07

**Decisão:** cada back usa Clean Architecture em quatro projetos, com um mediator implementado no próprio projeto. Nenhuma biblioteca de mediator.

**Motivo:** escolha do autor; o exagero faz parte da proposta.

**Consequência:** o mediator precisa de testes próprios e existe em duas cópias. Substitui o Vertical Slice do template original.
