# Pendências — Stupid Calculator

Lista viva de decisões em aberto e achados de segurança. Mantida pela skill `relatorio-sessao`. Quando algo for resolvido, registre a decisão e remova daqui.

Última atualização: 2026-12-07

## Decisões do usuário

| ID | O que decidir | Recomendação | Trava |
|---|---|---|---|
| DEC-01 | Atraso artificial no processamento, para a linha do tempo ser visível | Sim, configurável e zero nos testes | Story do processamento |

## Achados de segurança em aberto

| Severidade | Achado | Encaminhamento |
|---|---|---|
| Baixa | `npm run dev` do front aceita conexões de outras máquinas da rede | Usar `next dev -H 127.0.0.1` no script |
| Baixa | `AllowedHosts: "*"` no `appsettings.json` da API de notificação | Restringir ao configurar a API, como na de enfileiramento |

## Pendências de documentação

## Pendências técnicas

- Trocar o serviço simulado do front (`services/calculoSimulado.ts`) pela integração real (`calculoApi.ts` e `calculoHub.ts`) quando as APIs existirem.
- API de enfileiramento (com o autor): instalar RabbitMQ.Client e implementar `PublicadorRabbitMq` (corpo vazio quebra o build); atualizar o teste que espera `500` enquanto ele não existe. A entidade `Calculo` ainda não é usada.
- Alinhar `docs/arquitetura.md` e a rule `dotnet-api.md` com `UseCases/<CasoDeUso>/` (sem o nível `Calculos/`).
- A raiz do projeto não é um repositório git; só o front tem `.git`.
- API de notificação: aplicar a mesma estrutura da de enfileiramento (referências entre projetos, remover template, `Dockerfile` com os quatro `.csproj`, projeto de testes).
- Padronizar `WebHook.*` e `Webhook.Api` (a diferença de maiúscula quebra caminhos em Linux).
- Incluir as duas APIs e o front no `docker-compose.yml`.
- Remover `Monolito_Modular/` quando não servir mais de referência (está no `.gitignore`).
