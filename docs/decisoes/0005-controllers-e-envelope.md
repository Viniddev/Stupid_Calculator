# 0005 — Controllers e resposta em envelope

Data: 2026-12-07

**Decisão:** as APIs usam controllers, com a organização do projeto de referência do autor (`Common/`, `Extensions/`, um `DependencyInjection.cs` por camada), e respondem no envelope `{ success, data, message }`. Substitui a escolha anterior de Minimal APIs.

**Motivo:** escolha do autor, para seguir a estrutura que já conhece.

**Consequência:** o front lê `success` antes de usar `data`. Ficaram de fora da referência o banco, o JWT, a classe estática de configuração e o FluentAssertions 8, que exige licença paga para uso comercial.
