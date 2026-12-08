# Arquitetura

## O problema

Somar dois números inteiros. Todo o resto é proposital.

## Peças

| Peça | Pasta | Responsabilidade |
|---|---|---|
| Front | `react-front-end-stupid-calculator/` | Dois campos, botão de enviar, resultado e linha do tempo dos estados |
| API de enfileiramento | `dotnet-back-end-enqueue/` | Valida o pedido, gera o `CalculoId`, publica na fila, responde `202` |
| RabbitMQ | container | Fila durável entre as duas APIs |
| API de notificação | `dotnet-back-end-websocket/` | Consome a fila, soma e avisa o front pelo SignalR |

```
front ──POST /api/v1/agendar-calculo──► enfileiramento ──► RabbitMQ ──► notificação
  ▲                                                                        │
  └────────────────────────────── SignalR ─────────────────────────────────┘
```

A pasta `websocket` leva o nome do transporte: o aviso ao front é por SignalR sobre WebSocket.

## Estados

`Requested` → `Queued` → `Processing` → `Completed`, com `Failed` para erro. Os nomes são exatamente esses.

| Estado | Quem define | Quando |
|---|---|---|
| `Requested` | API de enfileiramento | Pedido válido recebido |
| `Queued` | API de enfileiramento | Broker confirmou a publicação (o horário registrado é o do envio) |
| `Processing` | API de notificação | Mensagem consumida |
| `Completed` | API de notificação | Soma calculada |
| `Failed` | API de notificação | Estouro de inteiro ou erro inesperado |

Status só avança. O servidor é a única fonte do status; o front nunca o envia.

## Contrato HTTP

`POST /api/v1/agendar-calculo`

```json
{ "primeiraParcela": 2, "segundaParcela": 3 }
```

`202 Accepted`

```json
{
  "success": true,
  "data": {
    "calculoId": "3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11",
    "status": "Queued",
    "solicitadoEm": "2026-12-07T12:00:00Z",
    "enfileiradoEm": "2026-12-07T12:00:00.010Z"
  }
}
```

Em erro, o corpo é `{ "success": false, "message": "..." }`.

| Código | Quando |
|---|---|
| `400` | Campo ausente, não inteiro ou fora do intervalo de 32 bits |
| `429` | Limite de requisições excedido |
| `503` | Broker indisponível ou publicação não confirmada |

As parcelas são `int?` no pedido, para que campo ausente seja recusado em vez de virar zero.

## Camadas

Os dois backs têm os mesmos quatro projetos.

| Projeto | Contém | Referencia |
|---|---|---|
| `Domain` | Entidade `Calculo`, value objects, `StatusDoCalculo`, transições, eventos, interfaces, `ViewModel` | ninguém |
| `Application` | Mediator, commands, queries, handlers, validadores, contratos | `Domain` |
| `Infrastructure` | RabbitMQ, SignalR, armazenamento em memória | `Application` |
| `Api` | Controllers, hubs, `Common/`, `Extensions/`, `Program.cs` | `Application` e, só para a DI, `Infrastructure` |

## Mediator próprio

Cada back tem a sua cópia em `Application/Mediator/`.

| Tipo | Papel |
|---|---|
| `IMediator` | `Send` para um handler; `Publish` para eventos |
| `IRequest<TResposta>` | Marca commands e queries |
| `IRequestHandler<TRequest, TResposta>` | Um handler por request |
| `INotificationHandler<TEvento>` | Reage a eventos de domínio |
| `IPipelineBehavior<TRequest, TResposta>` | Etapas antes e depois do handler |
| `IValidator<TRequest>` | Executado pelo behavior de validação |

O `Domain` declara os eventos (`IEventoDeDominio`); o handler os publica depois da transição.

## Nomes

| Conceito | Nome |
|---|---|
| Entidade e identificador | `Calculo`, `CalculoId` |
| Operandos e resultado | `PrimeiraParcela`, `SegundaParcela`, `Soma` |
| Interfaces (`Domain/Interfaces/`) | `INotificadorDeCalculo`, `IArmazenamentoDeCalculos` |
| Interface (`Application/Interfaces/`, usa um contrato) | `IPublicadorDeMensagem` |
| Mensagem da fila | `CalculoSolicitado` |
| Casos de uso | `AgendarCalculoCommand`, `ProcessarCalculoCommand`, `ObterHistoricoDoCalculoQuery` |

## Estrutura alvo

```
Stupid_Calculator/
├─ README.MD
├─ CLAUDE.md
├─ .gitignore
├─ env.example                    # variáveis do RabbitMQ, sem valores reais
├─ docker-compose.yml             # RabbitMQ; as APIs e o front entram depois
├─ docs/
│  ├─ arquitetura.md
│  ├─ mensageria.md
│  ├─ tempo-real.md
│  └─ decisoes/                   # um registro curto por escolha
├─ react-front-end-stupid-calculator/
│  ├─ app/                        # rotas (App Router)
│  ├─ components/                 # um componente por pasta
│  │  ├─ ui/                      # componentes shadcn portados para SCSS
│  │  ├─ formularioDeCalculo/
│  │  ├─ resultadoDoCalculo/
│  │  └─ linhaDoTempoDoCalculo/
│  ├─ hooks/                      # forms/ e calculo/
│  ├─ store/                      # Redux Toolkit
│  ├─ services/                   # calculoApi.ts e calculoHub.ts
│  ├─ constants/  @types/  utils/
│  └─ Testes/                     # Vitest
├─ dotnet-back-end-enqueue/       # API de enfileiramento
│  ├─ Enqueue.Domain/             # Entities/, Interfaces/, ViewModel/
│  ├─ Enqueue.Application/        # Mediator/, Contratos/, UseCases/Calculos/<CasoDeUso>/
│  ├─ Enqueue.Infrastructure/     # Mensageria/
│  ├─ Enqueue.Api/                # Common/, Controllers/, Extensions/
│  └─ tests/Enqueue.Tests/
└─ dotnet-back-end-websocket/     # API de notificação
   ├─ WebSocket.Domain/           # Entities/, Interfaces/, ViewModel/
   ├─ WebSocket.Application/      # Mediator/, Contratos/, UseCases/Calculos/<CasoDeUso>/
   ├─ WebSocket.Infrastructure/   # Mensageria/, TempoReal/, Armazenamento/
   ├─ WebSocket.Api/              # Common/, Controllers/, Extensions/, Hubs/
   └─ tests/WebSocket.Tests/
```
