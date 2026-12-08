---
paths:
  - "**/*.ts"
  - "**/*.tsx"
  - "**/*.scss"
  - "**/*.css"
---

# Frontend — Next.js / React

> ⛔ **INEGOCIÁVEL NESTA STACK** (são mandamentos do `CLAUDE.md`)
> 1. **Um componente por arquivo, sempre.** Nenhuma exceção — nem skeleton, nem "not found", nem item de lista minúsculo.
> 2. **Arquivo de componente não é poluído com o que pode ter arquivo próprio**: functions → hooks; estilos → `.scss`; constantes → `constants/`; interfaces/types → `@types`.
> 3. **Componente não recebe muitas props** (máximo 5). Passou disso, divida o componente ou mova o estado.
> 4. **Estado compartilhado entre componentes vai para o gerenciador global (Redux Toolkit)** — nunca prop drilling.
> 5. **Todo componente tem pasta própria** (`.tsx` + `.scss`).
> 6. **Nada de chamada HTTP direto em componente visual.**
> 7. **Nunca `dangerouslySetInnerHTML` com conteúdo de usuário sem sanitização.**

Stack: Next.js 16 (App Router) · React 19 · TypeScript · Redux Toolkit · shadcn portado para SCSS (primitivos Radix) · Sass · `fetch` · `@microsoft/signalr`. **Sem Tailwind** e sem PrimeReact.

Antes de codar, leia o guia relacionado em `node_modules/next/dist/docs/`: esta versão do Next.js tem mudanças incompatíveis (ver `AGENTS.md` do front).

## Regra: arquivo de componente limpo

O arquivo `.tsx` do componente contém **só** o componente: imports, a função que retorna JSX e handlers simples. Todo o resto tem arquivo próprio:

| O quê | Onde vai | Nunca |
|---|---|---|
| Functions (lógica, formatadores, validadores, derivação de dados) | hook do componente/feature em `hooks/`; se for puro e sem estado/efeito, `utils/` | declarada solta no `.tsx` |
| Estilos | `.scss` do componente | `style={{...}}` inline, objetos de estilo no `.tsx` |
| Constantes (textos fixos, opções de select, limites, chaves, URLs) | arquivo em `constants/` (ex.: `constants/<feature>.ts`) | `const` no topo do `.tsx` |
| Interfaces e types (props, entidades, enums de string) | arquivo em `@types` | declarados no `.tsx` |

- Em `@types`, reutilize o arquivo de domínio existente quando fizer sentido (ex.: `@types/ICalculo.ts`) em vez de um arquivo por componente. Interface que depende de `ReturnType<typeof useAlgumHook>` pode ficar em `@types` usando `import type` do hook.
- Handlers simples dentro do corpo do componente (que só chamam callbacks de props/hooks) não precisam ser extraídos.
- Encontrou arquivo de componente poluído que a tarefa toca? Extraia antes de seguir.

## Regra: props e estado compartilhado

- Componente recebe no máximo 5 props. Mais que isso é sinal de que ele faz coisas demais (divida) ou de que está recebendo estado que deveria vir do store.
- Prefira composição (`children`, componentes menores) a uma prop de configuração para cada variação.
- **Estado usado por mais de um componente que não seja pai/filho direto → Redux Toolkit.** Nunca repasse estado por várias camadas de props (prop drilling).
- Estado puramente local de UI (aberto/fechado, valor de input antes de enviar) continua local com `useState`.

Organização do Redux:

```
store/
├─ store.ts            # makeStore / configureStore
├─ hooks.ts            # useAppDispatch, useAppSelector tipados
├─ StoreProvider.tsx   # provider client-side
└─ slices/
   └─ <feature>Slice.ts
```

- Um slice por domínio/feature; selectors junto do slice.
- Componentes consomem via `useAppSelector`/`useAppDispatch` (ou por um hook da feature que encapsula isso) — nunca `useSelector`/`useDispatch` sem tipo.
- No App Router, o store é criado por requisição (`makeStore`) dentro de um Client Component provider; Server Components não acessam o store.
- Dados de servidor: `services/` + slice; sem RTK Query.

## Regra: um componente por arquivo

- Cada componente — loading/skeleton, "not found", item de lista, botão composto — vai para o próprio `.tsx`, com uma única função que retorna JSX, exportada como default.
- Se perceber que vai declarar uma segunda função de componente no arquivo, pare e crie o arquivo novo antes.
- Tamanho ou uso exclusivo não justificam agrupar.
- Encontrou arquivo existente violando isso? Extraia todos os componentes **antes** de qualquer outra alteração naquele arquivo.

## Regra: pasta própria por componente

- Todo componente ganha pasta com `.tsx` + `.scss` (ex.: `components/linhaDoTempoDoCalculo/`).
- Não adicione `.tsx`/`.scss` soltos direto em pasta de feature com múltiplos componentes.
- Ao extrair componente que usa classes de um `.scss` compartilhado da feature, pode importar o compartilhado — mas o `.tsx` sempre é separado.

## Regra: organização de `hooks/`

- `hooks/get/` — busca de dados.
- `hooks/forms/` — formulário/estado de tela.
- `hooks/auth/` — autenticação/sessão/usuário atual.
- `hooks/<feature>/` — feature grande com hooks próprios.
- Arquivo em `hooks/` só existe se for hook de verdade (usa `useState`/`useEffect`/outro hook). Utilitário sem estado vai para `utils/`.
- Sem interfaces/types dentro do hook (vão para `@types`).
- Constantes de negócio/config compartilhada (tamanho de página, regra espelhada do back) vão para `constants/`. Constantes pequenas, privadas e locais (ex.: debounce) podem ficar no hook.

## Estrutura do projeto

```
app/  components/{ui,<componente>}/  hooks/{forms,calculo}/  store/
services/  constants/  @types/  utils/  Testes/
```

- Analise a estrutura atual antes de alterar; preserve a organização.
- Não mova arquivos nem crie estruturas novas sem necessidade.
- Reutilize componentes, hooks, utilitários e padrões existentes.

## Componentização

- Componentes pequenos, reutilizáveis, com responsabilidade clara; evite componentes gigantes.
- Antes de criar, verifique se existe equivalente; não duplique por pequenas diferenças.
- Muita lógica/estado/JSX ou múltiplas responsabilidades → separe em componentes menores, hooks ou funções auxiliares.

## React

- Preserve o padrão atual de estado; evite estado duplicado.
- Não use estado local quando a informação já existe em contexto/store.
- Não use `useEffect` para derivar valores calculáveis diretamente.

## Hooks

- Centralize regras e chamadas complexas fora dos componentes visuais.
- Responsabilidade clara; nada de hook genérico misturando fluxos.
- Procure hooks existentes antes de criar.

## Next.js

- Respeite Server vs Client Components; não adicione `"use client"` sem necessidade.
- Client Component só para estado, eventos, APIs do navegador ou hooks do React.

## Biblioteca de UI (shadcn com SCSS)

- Priorize os componentes já portados em `components/ui/` antes de solução própria.
- O shadcn oficial depende do Tailwind: porte o componente à mão (estrutura + primitivo Radix + `.scss`). Não use `shadcn add` nem classes Tailwind.
- Arquivo do shadcn que declara vários componentes é dividido, um por arquivo.
- Para modais, procure dialogs existentes antes de criar; mantenha comportamento e layout consistentes.

## Estilos

- Padrão adotado: Sass com CSS Modules (`.module.scss`); só `app/globals.scss` é global.
- Estilo sempre no `.scss` do componente (ou no `.scss` compartilhado da feature) — `style={{...}}` inline é proibido.
- Evite duplicação; prefira classes reutilizáveis; preserve responsividade.

## Chamadas e formulários

- Reutilize serviços/hooks/camadas existentes para HTTP. HTTP em `services/calculoApi.ts`; SignalR em `services/calculoHub.ts`.
- Reutilize componentes e mensagens de validação existentes; não espalhe regra de negócio em vários componentes.
- Não altere contratos de API sem necessidade.

## Testes

- Vitest, sempre na pasta `Testes/` na raiz do front, cobertura mínima de 80% — ver `stacks/vitest.md`.
- Nunca crie `*.test.tsx` ao lado do componente nem pastas `__tests__/`.

## Semântica e acessibilidade

- HTML semântico (`header`, `nav`, `main`, `section`, `article`, `footer`); `button` para ação e `a` para navegação — nunca `div` clicável.
- Hierarquia de headings sem pular níveis; um `h1` por página.
- Todo campo de formulário com `label` associado; ARIA só quando o HTML nativo não resolve.

## Segurança específica do frontend

- `dangerouslySetInnerHTML` só com conteúdo sanitizado.
- URL de redirect vinda de query/param é validada contra allowlist (open redirect).
- Esconder botão/rota não é controle de acesso — a API por trás sempre revalida.
- Variáveis `NEXT_PUBLIC_*` são expostas ao browser: nunca coloque segredo nelas.
- Validação de formulário é UX; a regra relevante é reforçada no backend.
