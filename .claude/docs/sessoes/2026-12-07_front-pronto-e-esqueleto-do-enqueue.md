# Sessão 2026-12-07 — front pronto e esqueleto do enqueue

## Estado ao fim da sessão

- Git: a raiz **não é um repositório**. Só o front tem `.git`, com o commit inicial do Next.js e o resto sem commit.
- Enqueue: **build quebrado** (`CS0161`). `PublicadorRabbitMq.PublicarAsync` está com o corpo vazio (implementação do autor em andamento). Testes do back não rodam assim.
- Enqueue, último estado verde (antes dessa edição): 50 testes; 98,5% linha, 97,9% branch, 93,5% método.
- Front: 60 testes passando, 100% de cobertura, lint e tipos limpos. `npm run build` não foi repetido depois do ajuste do envelope.
- Notificação (`dotnet-back-end-webhook`): esqueleto do template.
- Nunca executados: a API, o RabbitMQ e a imagem Docker. O `.env` não existe e o `RabbitMQ.Client` não está instalado.
- Próximo passo: implementar o publicador do enqueue.

## Por onde continuar

1. Copiar `env.example` para `.env`, preencher (sem `guest`) e rodar `docker compose up -d rabbitmq`.
2. Em `dotnet-back-end-enqueue/`: `dotnet add Enqueue.Infrastructure package RabbitMQ.Client`.
3. Guardar as credenciais da API em `dotnet user-secrets` (projeto `Enqueue.Api`), nunca no `appsettings`.
4. Implementar `Enqueue.Infrastructure/Mensageria/PublicadorRabbitMq.cs` conforme `docs/mensageria.md`: fila `calculos.solicitados`, DLX, mensagem persistente, publisher confirms; `true` se confirmado, `false` se falhar.
5. Trocar o teste `Agendar_NaoDeveResponderQueued_EnquantoOPublicadorNaoForImplementado` (espera `500`).
6. Testar com `Enqueue.Api/Enqueue.Api.http` e conferir a fila em `http://localhost:15672`.
7. Depois: API de notificação.

Atenção no passo 4: o limite de cobertura vale por módulo, e teste unitário não usa RabbitMQ real. Planejar como testar a `Infrastructure` antes de escrever muita coisa nela.

## Regras de trabalho combinadas

- Agentes bloqueados no auto mode (hook do `context-mode` altera a chamada). O autor pediu para o Claude implementar direto.
- A lógica do RabbitMQ é do autor.
- Ajuste visual: não precisa rodar nada nem abrir navegador.

## Documentos criados/alterados

| Arquivo | Conteúdo |
|---|---|
| `docs/arquitetura.md`, `mensageria.md`, `tempo-real.md` | Fluxo, contratos e estratégia do SignalR |
| `docs/decisoes/0001`–`0005` | Decisões registradas |
| `.claude/rules/stacks/dotnet-api.md` | Substitui `dotnet-minimal-api.md` |
| `docs/prototype.png` | Protótipo da tela |

## Decisões tomadas

| ID | Decisão |
|---|---|
| 0001–0004 | Mediator próprio; contratos copiados; `BackgroundService` + SignalR; shadcn com SCSS |
| 0005 | Controllers e envelope `{ success, data, message }` |
| — | Rota do enqueue: `POST /api/v1/agendar-calculo` |
| — | Correlação front ↔ notificação pelo `calculoId` (grupo do SignalR), nunca pelo `connectionId` |
| — | Casos de uso em `Application/UseCases/<CasoDeUso>/` (o autor removeu o nível `Calculos/`) |

## Código entregue

| Parte | Arquivos principais |
|---|---|
| Tela do front | `components/`, `store/slices/calculoSlice.ts`, `services/calculoSimulado.ts` |
| Telas do Next | `app/not-found.tsx`, `error.tsx`, `global-error.tsx`, `loading.tsx` |
| Enqueue: base | `Enqueue.Api/Common/`, `Extensions/`, `Enqueue.Application/Mediator/`, `tests/Enqueue.Tests/` |
| Enqueue: caso de uso | `AgendaCalculoController`, `UseCases/AgendarCalculo/`, `IPublicadorDeMensagem`, `CalculoSolicitado` |
| Infra | `docker-compose.yml` (só RabbitMQ), `env.example` |

Contratos para as próximas etapas:

- Resposta: `202` com `data: { calculoId, status: "Queued", solicitadoEm, enfileiradoEm }`; `400`, `429`, `503`.
- Mensagem da fila: JSON em `docs/mensageria.md`; a notificação precisa de uma cópia de `CalculoSolicitado`.

## Achados de segurança

| Severidade | Achado | Encaminhamento |
|---|---|---|
| Baixa | `npm run dev` aceita conexões de outras máquinas da rede | `next dev -H 127.0.0.1` |
| Baixa | `AllowedHosts: "*"` na API de notificação | Restringir ao configurar a API |

Nenhuma revisão independente de `tech-lead` ou `seguranca` foi feita.

## Pendências do usuário (ações manuais)

1. Passos 1 a 4 de "Por onde continuar".
2. Decidir o versionamento: `git init` na raiz exige tratar o `.git` que existe dentro do front. Hoje back e documentação não têm histórico.

## Pendências de decisão

| ID | Assunto | Trava |
|---|---|---|
| DEC-01 | Atraso artificial no processamento | Story do processamento |

## Pendências técnicas menores

- Documentação e rule ainda citam `UseCases/Calculos/<CasoDeUso>/`.
- A entidade `Calculo` não é usada pelo handler.
