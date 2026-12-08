---
paths:
  - "**/Testes/**"
  - "**/vitest.config.*"
  - "**/vitest.setup.*"
---

# Testes frontend — Vitest

Complementa `rules/geral/testes.md`.

> ⛔ **INEGOCIÁVEL NESTA STACK**
> - **Todo teste do front fica na pasta `Testes/` na raiz do projeto front** — nunca ao lado do componente, nunca em `__tests__/` espalhado.
> - **Cobertura mínima de 80%** (linhas, funções, branches e statements), garantida pelo `thresholds` do Vitest.
> - **Nunca chamar API real** em teste: mocke o serviço/cliente HTTP.

## Ferramentas

- Vitest + `@vitest/coverage-v8`.
- `@testing-library/react`, `@testing-library/user-event` e `jsdom`. Sem MSW: mocke os módulos de `services/`.
- Use as libs já adotadas; não introduza outra.

## Estrutura

`Testes/` espelha o caminho do arquivo testado, com sufixo `.test.ts` / `.test.tsx`:

```
react-front-end-stupid-calculator/
├─ components/btnDarkMode/btnDarkMode.tsx
├─ hooks/get/usePosts.ts
├─ utils/date.ts
└─ Testes/
   ├─ components/btnDarkMode/btnDarkMode.test.tsx
   ├─ hooks/get/usePosts.test.ts
   └─ utils/date.test.ts
```

Arquivos de apoio (setup, mocks, fixtures) ficam em `Testes/_setup/` e `Testes/_mocks/`.

## Configuração de referência

```ts
import { defineConfig } from 'vitest/config';

export default defineConfig({
  test: {
    include: ['Testes/**/*.test.{ts,tsx}'],
    environment: 'jsdom',
    setupFiles: ['Testes/_setup/setup.ts'],
    coverage: {
      provider: 'v8',
      include: ['app/**', 'components/**', 'hooks/**', 'store/**', 'services/**', 'utils/**'],
      exclude: ['Testes/**', '**/*.d.ts', '@types/**'],
      thresholds: { lines: 80, functions: 80, branches: 80, statements: 80 },
    },
  },
});
```

## O que testar

- **Utils e regras puras**: todos os ramos, incluindo limites e entradas inválidas.
- **Hooks**: estados de loading, sucesso, erro e vazio (`renderHook`).
- **Componentes**: comportamento visível ao usuário — renderização por estado, interação, mensagens de validação. Consulte elementos por papel/label acessível (`getByRole`, `getByLabelText`), o que também valida a semântica do HTML.
- Não teste detalhe de implementação (estado interno, nomes de classe CSS, snapshot gigante).

## Nomeação

```ts
describe('formatarData', () => {
  it('retorna "hoje" quando a data é do dia atual', () => { ... });
  it('lança erro quando a data é inválida', () => { ... });
});
```

## Execução

```bash
npx vitest run --coverage
```

A tarefa só está pronta quando o comando passa **e** o threshold de 80% é atingido.
