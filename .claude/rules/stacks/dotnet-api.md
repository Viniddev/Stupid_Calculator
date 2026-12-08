---
paths:
  - "**/*.cs"
  - "**/*.csproj"
  - "**/appsettings*.json"
---

# Backend — ASP.NET Core .NET 9 / Controllers / Clean Architecture

> ⛔ **INEGOCIÁVEL NESTA STACK** (são mandamentos do `CLAUDE.md`)
> 1. **Clean Architecture + Mediator próprio**: `Api → Application → Domain`, `Infrastructure → Application`. Nenhuma biblioteca de mediator.
> 2. **Uma classe por arquivo** — vale para todo tipo (classe, record, interface, enum).
> 3. **Handler orquestra, não acumula** — regra de negócio no `Domain`; método auxiliar em classe própria, com interface, na pasta do caso de uso.
> 4. **Injeção de dependência sempre, e nunca depender de implementação concreta** — toda dependência é recebida pela sua interface.
> 5. **Interfaces pequenas e coesas** — nada de interface com muitos métodos.
> 6. **Controller e hub não contêm regra de negócio.**
> 7. **Nunca `.Result` / `.Wait()`.** Fluxo assíncrono completo, com `CancellationToken` propagado.

Stack: ASP.NET Core · .NET 9 · C# · Controllers · Primary Constructors · Nullable Reference Types · RabbitMQ.Client · SignalR · Swashbuckle.

Validação é feita pelo behavior do mediator próprio (`IValidator<TRequest>`), sem biblioteca externa.

## Antes de implementar

1. Leia `docs/arquitetura.md` (e `mensageria.md` / `tempo-real.md` conforme o caso).
2. Analise o fluxo atual.
3. Identifique qual das duas APIs e qual camada são afetadas.
4. Procure casos de uso semelhantes e siga o mesmo formato.

Só depois altere código.

## Camadas

A API de enfileiramento é a referência de estrutura; a de notificação segue o mesmo formato.

```
<Projeto>.Domain/
├─ Entities/                              # entidade, status, transições, eventos
├─ Interfaces/                            # abstrações implementadas fora do Domain
└─ ViewModel/{Request,Response}/          # BaseResponse<T> e corpos de pedido/resposta
<Projeto>.Application/
├─ DependencyInjection.cs                 # AddApplication()
├─ Mediator/                              # mediator próprio e behaviors
├─ Contratos/                             # mensagens da fila (cópia por back)
└─ UseCases/Calculos/
   └─ SolicitarCalculo/                   # command, handler, validator
<Projeto>.Infrastructure/                 # DependencyInjection.cs, Mensageria/, TempoReal/, Armazenamento/
<Projeto>.Api/
├─ Program.cs                             # só chama as extensões
├─ Common/                                # BuilderExtensions, AppExtensions, Swagger, erros
├─ Controllers/<Assunto>/
├─ Extensions/                            # ApiResult, ServiceResultExtensions
└─ Hubs/                                  # só na API de notificação
```

- Caso de uso novo = pasta nova em `Application/UseCases/Calculos/`.
- Uma interface em `Domain/Interfaces/` não pode citar tipo da `Application`.
- Os dois backs não referenciam código um do outro.

## Uma classe por arquivo

- Cada classe, record, interface e enum no seu próprio arquivo, com o mesmo nome do tipo.
- Vale também para tipos "pequenos" (enum de 2 valores, record de request).

## Dependency Injection

- Toda dependência é recebida via construtor primário **pela interface**, nunca pela classe concreta.
- Nunca `new` de service/helper/repository/client; nunca Service Locator (`IServiceProvider.GetService` no meio da regra). A exceção é o próprio mediator, que resolve handlers pelo container.
- Registro de DI por camada (`AddApplication()`, `AddInfrastructure()`).
- Handlers, validadores e handlers de evento da `Application` são registrados sozinhos pelo `AddMediator`.
- Configuração por `IOptions<T>`, validada na inicialização; sem classe estática mutável.

## Controllers e hubs

- `[ApiController]`, um controller por assunto e operação, em `Controllers/<Assunto>/`.
- Apenas recebem parâmetros, enviam o command/query pelo mediator e devolvem `response.ToActionResult()`.
- Sem validação complexa, integração externa ou regra de domínio.

## Respostas HTTP

- Envelope `{ success, data, message }` via `ApiResult` / `BaseResponse<T>`.
- Não altere os códigos HTTP definidos em `docs/arquitetura.md` sem necessidade.
- Erros não tratados passam por `ManipuladorDeExcecoes`; a mensagem ao client é genérica.

## C# moderno

Preferir: primary constructors, file-scoped namespaces, collection expressions, pattern matching, nullable reference types, async/await correto.

## Integrações externas

- RabbitMQ em `Infrastructure/Mensageria/`; SignalR em `Infrastructure/TempoReal/`. Consumidos sempre pela interface.
- Sempre com timeout e a política de retry **já configurada** — nunca uma abordagem paralela de retry.

## Logs e exceções

- `ILogger` no padrão existente; nunca logar token, segredo ou PII.
- Não capture exceção sem tratamento nem esconda erro.

## Segurança específica do backend .NET

- Controller público é marcado explicitamente com `[AllowAnonymous]`; omissão é erro de configuração.
- Endpoint que recebe ID de recurso valida posse/permissão (IDOR).
- CORS com allowlist explícita; método novo precisa entrar na política.
- Websocket não é protegido por CORS: valide o `Origin` das conexões do hub.
- Rate limiting e limite de corpo já são globais; não os desligue por endpoint sem justificativa.
- Deserialização de fonte externa usa tipos explícitos; sem polimorfismo não controlado.
- Validação de DTO (inclusive enums) antes de qualquer lógica/gravação.
