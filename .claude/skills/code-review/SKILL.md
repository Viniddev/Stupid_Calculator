---
name: code-review
description: Realiza code review estruturado em pull requests ou diffs locais, cobrindo bugs, segurança, performance, legibilidade e aderência às convenções do projeto. Use sempre que o usuário pedir para revisar código, revisar um PR, dar feedback sobre mudanças, ou verificar se um diff está pronto para merge — mesmo sem a palavra "review" (ex.: "dá uma olhada nisso antes de eu commitar", "isso tá bom pra subir?").
---

# Code Review

> ⛔ **INEGOCIÁVEL**: problema de segurança é sempre 🔴 Bloqueante e sempre reportado, mesmo que esteja em código adjacente ao diff.

## Processo

1. **Entenda o contexto antes de revisar**
   - `git diff` ou `git diff --staged`
   - Leia o código ao redor do diff, não só as linhas alteradas
   - Confira se os testes relacionados foram atualizados
   - Compare com as rules da stack em `.claude/rules/stacks/` e com os mandamentos do `CLAUDE.md`

2. **Categorias** (nesta ordem de prioridade)
   - **Corretude**: a lógica faz o que deveria? Edge cases e limites cobertos?
   - **Segurança**: input não validado, segredo exposto, injeção, IDOR, campo de confiança vindo do client
   - **Performance**: loops desnecessários, N+1, listener sem filtro, alocações excessivas
   - **Legibilidade/manutenção**: nomes claros, funções pequenas, sem duplicação, sem comentário inútil
   - **Convenções do projeto**: padrões já estabelecidos no repo

3. **Formato**
   - Severidade: 🔴 Bloqueante | 🟡 Sugestão | 🟢 Nitpick
   - Cada ponto: `arquivo:linha`, o que está errado, por que importa, sugestão concreta
   - Não invente problema para preencher lista — se está bom, diga

## O que NÃO fazer

- Reescrever o código inteiro sem pedido
- Tratar preferência pessoal como erro objetivo
- Ignorar o diff e revisar o arquivo inteiro sem necessidade

## Exemplo

```
🔴 src/auth.ts:42 — Token não é validado antes do decode. JWT malformado
   derruba a API com exceção não tratada. Sugestão: try/catch e 401.

🟡 src/utils/format.ts:15 — Duplica `formatCurrency` de src/lib/money.ts.
   Considere reaproveitar.

🟢 src/components/card/card.tsx:8 — Nome `x` pouco descritivo; `cardWidth`.
```
