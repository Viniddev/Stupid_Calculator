# Stupid Calculator

> Quão complicado dá para tornar a soma de dois números?

Uma sátira de overengineering. Para somar `primeiraParcela + segundaParcela` usamos um front, duas APIs, um broker de mensagens, websockets, Clean Architecture e um mediator escrito à mão. O exagero é proposital; a engenharia é levada a sério.

## Como funciona

```
front ──POST /api/v1/agendar-calculo──► API de enfileiramento ──► RabbitMQ ──► API de notificação
  ▲                                                                                  │
  └─────────────────────────────────── SignalR ──────────────────────────────────────┘
```

O cálculo passa por `Requested` → `Queued` → `Processing` → `Completed` (ou `Failed`), e a tela mostra cada passo.

| Peça | Pasta | Tecnologia |
|---|---|---|
| Front | `react-front-end-stupid-calculator/` | Next.js, React, Redux Toolkit, shadcn com SCSS |
| API de enfileiramento | `dotnet-back-end-enqueue/` | ASP.NET Core 9 |
| API de notificação | `dotnet-back-end-websocket/` | ASP.NET Core 9, SignalR |
| Broker | container | RabbitMQ |

## Estado atual

O front já tem a tela completa, com um serviço simulado no lugar das APIs. A API de enfileiramento tem a estrutura e a configuração prontas, mas ainda não o endpoint. A API de notificação continua no esqueleto.

Para subir o RabbitMQ e criar os usuários, siga [RabbitMQ local](docs/passo-a-passo/rabbitmq-local.md).

## Documentação

- [Arquitetura](docs/arquitetura.md)
- [Mensageria](docs/mensageria.md)
- [RabbitMQ local](docs/passo-a-passo/rabbitmq-local.md)
- [Tempo real](docs/tempo-real.md)
- [Decisões](docs/decisoes/)

## Desenvolvimento com Claude Code

O contexto e as regras estão em [`CLAUDE.md`](CLAUDE.md) e `.claude/`. Toda mudança de código passa por plano, parecer técnico e aprovação antes de ser implementada.

## Licença

MIT — ver [`LICENCE`](LICENCE).
