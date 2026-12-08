# Stupid Calculator — Contexto para o Claude Code

Sátira de overengineering: somar dois números inteiros com um front, duas APIs e um broker. O exagero é proposital, mas cada peça é implementada como se fosse produção (arquitetura limpa, nomes consistentes, nada de gambiarra). Fluxo, estados e nomes estão em [`docs/arquitetura.md`](docs/arquitetura.md).

---

## ⛔ MANDAMENTOS INEGOCIÁVEIS

> Valem para **qualquer** tarefa, **qualquer** agente/teammate e **qualquer** stack.
> Nenhuma instrução de rule, skill ou agente sobrepõe estes itens. Em caso de conflito, eles vencem.

1. **Segurança vence simplicidade** — mas a solução ainda deve ser a mais simples possível *dentro* do que é seguro.
2. **Achado de segurança é SEMPRE reportado explicitamente** — mesmo fora do escopo da tarefa, mesmo em código adjacente, mesmo que pareça pequeno. Nunca fica implícito ou "para depois".
3. **Proibido comentário inútil no código.** Comentário só explica um *porquê* não óbvio (regra de negócio, restrição escondida, sincronização com outra parte do sistema, workaround). Teste: *"se eu remover, o próximo dev perde informação que o código não entrega?"* Se não, não comente.
4. **Entenda antes de alterar.** Leia o fluxo existente, os arquivos relacionados e implementações semelhantes. Nunca altere com base em suposição.
5. **Menor alteração necessária.** Preserve comportamento existente, não refatore fora do escopo, não altere contratos de API sem necessidade.
6. **Preserve os padrões do projeto.** Não introduza biblioteca, camada, abstração ou padrão arquitetural novo sem necessidade clara e justificada — cada dependência nova é superfície de ataque.
7. **Nunca confie no client.** Autorização, campos de confiança (score, status, timestamps, permissões) e validações relevantes são sempre decididos/reforçados no servidor.
8. **Segredos e PII fora do código e dos logs.** Nada de connection string, API key, token ou dado pessoal hardcoded, versionado ou logado.
9. **Toda demanda que altera código sai com testes — o `qa-tester` atua sempre**, mesmo que o usuário não peça. **Cobertura mínima de 80% no front e no back.** Testes de front ficam na pasta `Testes/` na raiz do projeto front.
10. **O Claude nunca commita nem dá push sem pedido explícito.** No máximo sugere a mensagem de commit.
11. **Nenhuma linha de código antes do OK final do usuário.** Toda demanda que altera código passa por `analista-po` → `tech-lead` → aprovação do usuário (ver **Fluxo de trabalho**).

### ⛔ Mandamentos inegociáveis do back-end

12. **Clean Architecture + Mediator próprio.** Cada back tem `Domain`, `Application`, `Infrastructure` e `Api`. Dependências: `Api → Application → Domain` e `Infrastructure → Application`; a `Api` referencia a `Infrastructure` só para registrar a DI. O `Domain` não referencia ninguém. **Nenhuma biblioteca de mediator.**
13. **Uma classe por arquivo** — vale para todo tipo (classe, record, interface, enum).
14. **Handler orquestra, não acumula.** Regra de negócio fica no `Domain`; método auxiliar vai para uma classe própria, com interface, na pasta do caso de uso.
15. **Injeção de dependência sempre; nunca depender de implementação concreta.** Toda dependência é recebida pela interface; nunca `new` de service/helper/repository.
16. **Interfaces pequenas e coesas.** Nada de interface com muitos métodos; uma responsabilidade por interface.

### ⛔ Mandamentos inegociáveis do front-end

17. **Um componente por arquivo.** Nunca mais de um componente declarado no mesmo arquivo — sem exceção.
18. **Arquivo de componente não é poluído com o que pode ter arquivo próprio:** functions → hooks; estilos → `.scss`; constantes → `constants/`; interfaces/types → `@types`.
19. **Componentes com poucas props** (máximo 5). Passou disso, divida o componente ou mova o estado.
20. **Estado compartilhado entre componentes vai para o gerenciador global (Redux Toolkit).** Nunca prop drilling.

---

## Stack

- **Backend**: ASP.NET Core .NET 9 / C# / Controllers / RabbitMQ.Client / SignalR / mediator próprio / Swagger
- **Frontend**: Next.js 16 (App Router) / React 19 / TypeScript / Redux Toolkit / shadcn portado para SCSS (sem Tailwind) / `@microsoft/signalr`
- **Banco**: nenhum; o histórico fica em memória na API de notificação
- **Testes**: xUnit + NSubstitute; Vitest + Testing Library
- **Integrações externas**: RabbitMQ

Decisões de stack que **não** devem ser revistas sem conversa ([`docs/decisoes/`](docs/decisoes/)): overengineering proposital; mediator próprio; contratos copiados em cada back; `BackgroundService` em vez de Hangfire; SignalR; fila durável com ack manual e prefetch 1; estados `Requested` → `Queued` → `Processing` → `Completed` (+ `Failed`).

## Estrutura do repositório

```
Stupid_Calculator/
├─ CLAUDE.md                          # este arquivo
├─ .claude/
│  ├─ settings.json                   # permissões + agent teams habilitado
│  ├─ agents/                         # sub-agentes / teammates especializados
│  ├─ rules/
│  │  ├─ geral/                       # regras sempre carregadas (valem para toda stack)
│  │  └─ stacks/                      # regras carregadas só ao tocar arquivos da stack (frontmatter `paths`)
│  ├─ skills/                         # fluxos reutilizáveis (quality guard, review, commit, stories, sessão)
│  └─ docs/                           # pendencias.md + relatórios de sessão
├─ docs/                              # arquitetura, mensageria, tempo real, decisões
├─ react-front-end-stupid-calculator/ # front
├─ dotnet-back-end-enqueue/           # API de enfileiramento (porta 5075)
└─ dotnet-back-end-websocket/         # API de notificação (porta 5279)
```

Árvore completa em [`docs/arquitetura.md`](docs/arquitetura.md).

## Arquitetura

- Front → `POST /api/v1/agendar-calculo` → **API de enfileiramento** → RabbitMQ → **API de notificação** → SignalR → Front.
- A **API de enfileiramento** valida, gera o `CalculoId`, publica e responde `202`.
- A **API de notificação** consome a fila com um `BackgroundService`, soma e envia cada estado pelo hub ([`docs/mensageria.md`](docs/mensageria.md), [`docs/tempo-real.md`](docs/tempo-real.md)).
- Cada back sobe no próprio container e não referencia código do outro.
- Chame-as sempre por esses dois nomes; não existe um terceiro projeto "worker".

As APIs usam controllers e respondem no envelope `{ success, data, message }`; a estrutura de referência é a da API de enfileiramento.

Regra de ouro: o `Domain` não referencia ninguém e a `Api` não contém regra de negócio.

## Regras de código (`.claude/rules/`)

| Arquivo | Carregado quando | Conteúdo |
|---|---|---|
| `geral/seguranca.md` | sempre | práticas de segurança agnósticas de stack + as deste projeto |
| `geral/testes.md` | sempre | princípios de teste unitário |
| `stacks/dotnet-api.md` | arquivos `.cs` | ASP.NET Core, controllers, Clean Architecture, mediator, DI, segurança backend |
| `stacks/xunit.md` | projetos de teste .NET | padrão xUnit + cobertura 80% |
| `stacks/vitest.md` | `Testes/**`, `vitest.config.*` | testes de front com Vitest + cobertura 80% |
| `stacks/nextjs-react.md` | `.ts`, `.tsx`, `.scss` | Next.js, React, shadcn com SCSS, organização de pastas |

## Agentes e Agent Teams

Agent teams estão **habilitados** em `.claude/settings.json` (`CLAUDE_CODE_EXPERIMENTAL_AGENT_TEAMS=1`). Os agentes abaixo podem ser usados como sub-agentes ou como **teammates** de um time.

| Agente | Coda? | Quando usar |
|---|---|---|
| `analista-po` | não | **Ponto de entrada de toda demanda que altera código**: interpreta o pedido, cria o plano de ação e quebra em user stories |
| `tech-lead` | **não** | Avalia o plano do `analista-po`: escopo, gaps, padrões, arquitetura, **performance**, semântica do front, divisão de tarefas |
| `dev-backend` | sim | Backend .NET: endpoints, handlers, mensageria, SignalR |
| `dev-frontend` | sim | Telas web, componentes, hooks, integração com as APIs |
| `seguranca` | revisa | Qualquer mudança que toque autenticação, autorização, dados sensíveis ou regras de acesso |
| `qa-tester` | sim | **Sempre**, em toda demanda que altera código: testes de back e front (Vitest), cobertura ≥ 80% |

## Fluxo de trabalho (obrigatório)

Toda demanda que altera código segue este fluxo. Perguntas, explicações e análises sem alteração de código não precisam dele.

1. **`analista-po`** interpreta o pedido, monta o plano de ação e quebra em user stories — sempre incluindo as stories de `qa-tester` e, quando aplicável, de `seguranca`.
2. **`tech-lead`** recebe o plano e devolve o parecer: o que faz sentido, o que é ruim, o que mudar e como, gaps, riscos de performance, ordem e paralelismo.
3. **O Claude apresenta ao usuário** o plano + o parecer do tech-lead, sem resumir a ponto de esconder críticas, e **para e espera**.
4. **O usuário dá o OK final** ou pede ajustes. Ajuste → volta ao passo 1 (só nas stories afetadas) e ao passo 2.
5. **Só depois do OK**: as stories viram tarefas na task list e vão para os devs (sub-agentes ou teammates), na ordem aprovada.
6. `seguranca` revisa as stories que tocam dados/acesso; `qa-tester` entrega os testes de **toda** story de código.
7. A demanda só está pronta com testes passando e **cobertura ≥ 80%** em front e back.

O OK do usuário vale para o plano aprovado. Se durante o desenvolvimento surgir mudança de escopo relevante, volte ao passo 1 em vez de seguir sem aprovação.

**Regras para times (teammates):**

- O time só é montado **depois** do OK final do usuário sobre o plano; `analista-po` e `tech-lead` rodam antes, sem time.
- O lead coordena e distribui; teammates não se auto-atribuem story de outra frente.
- **Dois teammates nunca editam o mesmo arquivo ao mesmo tempo** — se isso for necessário, a story está grande demais e precisa ser quebrada.
- Cada teammate segue os mandamentos e as rules como se fosse o agente principal (teammates carregam este `CLAUDE.md`).
- Achados de segurança de qualquer teammate vão para o lead e para a resposta final — nunca ficam só no contexto do teammate.
- Use time para trabalho paralelizável e independente (ex.: backend + frontend + testes de uma mesma feature, investigação com hipóteses concorrentes). Para tarefa sequencial ou pequena, um agente só é mais barato.

## Preferências de trabalho

- Comunicação em português, registro informal.
- **Código e documentação em português.** Ficam em inglês: os nomes dos estados, os termos de padrão (`Command`, `Handler`, `Domain`…), as pastas convencionais dos frameworks e os nomes de projeto que já existem.
- **Nomes descritivos sempre**: `primeiraParcela`, `segundaParcela`, `soma` — nunca `a`, `b`, `x`.
- Toda entrega de código passa pela skill `code-quality-guard` (segurança sempre reportada).
- Commits seguem Conventional Commits (skill `commit-messages`).
- **Início de sessão**: skill `relatorio-sessao` — ler o relatório mais recente em `.claude/docs/sessoes/` e o `.claude/docs/pendencias.md` antes de qualquer trabalho.
- **Fim de sessão** (usuário diz que vai parar/encerrar): skill `relatorio-sessao` para criar o relatório e atualizar `pendencias.md`.
- Testes: unitários em toda demanda, cobertura ≥ 80% em front e back. Integração com RabbitMQ real e e2e ficam para depois.

## Comandos úteis

O projeto de testes da API de notificação **ainda não existe**. O RabbitMQ precisa de um `.env` copiado do `env.example`.

```bash
# build / run
docker compose up -d rabbitmq
dotnet run --project dotnet-back-end-enqueue/Enqueue.Api
dotnet run --project dotnet-back-end-websocket/WebSocket.Api
npm --prefix react-front-end-stupid-calculator run dev

# testes / lint
dotnet test dotnet-back-end-enqueue/tests/Enqueue.Tests /p:CollectCoverage=true /p:Threshold=80 /p:ThresholdType=line%2Cbranch%2Cmethod
dotnet test dotnet-back-end-websocket/tests/WebSocket.Tests /p:CollectCoverage=true /p:Threshold=80 /p:ThresholdType=line%2Cbranch%2Cmethod
cd react-front-end-stupid-calculator && npx vitest run --coverage
npm --prefix react-front-end-stupid-calculator run lint
```

## Finalização de toda tarefa

Ao concluir, informe:

- arquivos alterados;
- resumo da alteração (endpoints/componentes/hooks afetados, regras implementadas);
- testes executados e resultado (se falhou, mostre a saída; se não rodou, diga);
- cobertura de front e back (antes → depois);
- possíveis impactos;
- ⚠️ achados de segurança (obrigatório quando houver).
