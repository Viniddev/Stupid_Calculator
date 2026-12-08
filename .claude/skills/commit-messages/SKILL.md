---
name: commit-messages
description: Gera mensagens de commit seguindo Conventional Commits (feat, fix, refactor, security, docs, test, chore etc.) a partir do diff staged. Use sempre que o usuário pedir para "fazer um commit", "escrever a mensagem do commit", "gerar commit message", ou disser algo como "commita isso pra mim" — mesmo sem pedir o formato explicitamente.
---

# Commit Messages

> ⛔ **INEGOCIÁVEL**: o Claude **não commita nem dá push** sem pedido explícito do usuário para aquele commit. Por padrão, só sugere a mensagem.

## Processo

1. `git diff --staged` (ou `git diff` se nada estiver staged — avise o usuário).
2. Se o diff misturar mudanças não relacionadas, avise e sugira separar em commits.
3. Gere a mensagem no formato abaixo.

## Formato

```
<tipo>(<escopo opcional>): <resumo até 72 caracteres, imperativo, sem ponto final>

<corpo opcional: o quê e por quê, não como>

<footer opcional: BREAKING CHANGE, Closes #123>
```

## Tipos

| Tipo | Quando usar |
|---|---|
| `feat` | Funcionalidade nova visível para o usuário |
| `fix` | Correção de bug |
| `security` | Mudança motivada primariamente por segurança (fica visível no histórico mesmo que tecnicamente fosse um `fix`) |
| `refactor` | Mudança sem alterar comportamento externo |
| `perf` | Melhoria de performance |
| `test` | Adição/ajuste de testes |
| `docs` | Documentação (README, CLAUDE.md, rules) |
| `chore` | Configuração, dependências, tooling |
| `style` | Formatação sem mudança de lógica |
| `build` / `ci` | Build e pipeline |

## Regras

- Imperativo: "adiciona", "corrige" — nunca "adicionado"/"adicionando".
- Escopo = módulo/feature/camada (`enfileiramento`, `notificacao`, `front`, `infra`); omita se não for óbvio.
- Corpo só quando o porquê não é óbvio pelo diff.
- `BREAKING CHANGE:` no footer se quebra compatibilidade.
- Nunca invente contexto (ex.: número de issue não informado).

## Exemplos

```
fix(auth): valida token antes de decodificar JWT

Token malformado causava exceção não tratada e derrubava a rota de
login. Agora retorna 401.

Closes #142
```

```
security(notificacao): valida a origem das conexões do hub
```
