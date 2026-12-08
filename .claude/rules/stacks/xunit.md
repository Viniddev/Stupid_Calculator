---
paths:
  - "**/*Tests*/**/*.cs"
  - "**/*Tests.cs"
  - "**/*Test.cs"
---

# Testes backend — xUnit

Complementa `rules/geral/testes.md`.

> ⛔ **INEGOCIÁVEL NESTA STACK**: cobertura mínima de **80%** (linha, branch e método), validada pelo threshold do coverlet. Abaixo disso, a demanda não está pronta.

## Ferramentas

- xUnit, NSubstitute para mocks e os asserts nativos do xUnit.
- Use as bibliotecas já adotadas; não introduza outra.

## Nomenclatura

`Metodo_DeveRetornarResultadoEsperado_QuandoCondicaoForValida`, ou o padrão já existente no projeto.

## Alterações em serviços existentes

- Procure testes existentes relacionados.
- Atualize os quebrados pela nova regra.
- Adicione testes para o comportamento novo.
- Garanta que os cenários antigos continuam passando.

## Execução

Cobertura com `coverlet.msbuild` no projeto de testes:

```bash
dotnet test dotnet-back-end-enqueue/tests/Enqueue.Tests /p:CollectCoverage=true /p:Threshold=80 /p:ThresholdType=line%2Cbranch%2Cmethod
dotnet test dotnet-back-end-websocket/tests/WebSocket.Tests /p:CollectCoverage=true /p:Threshold=80 /p:ThresholdType=line%2Cbranch%2Cmethod
```

Exclusões de cobertura, via `/p:Exclude` ou `[ExcludeFromCodeCoverage]`: `Program.cs`, registro de DI e contratos sem lógica.
