---
name: relatorio-sessao
description: Abre e fecha sessões de trabalho. No início, lê o relatório de sessão mais recente em .claude/docs/sessoes/ e o .claude/docs/pendencias.md para retomar o contexto. No fim (quando o usuário disser que vai parar, encerrar ou pedir o relatório), cria um relatório novo com o que foi feito e o que ficou pendente.
---

# Relatório de sessão

Relatórios ficam em `.claude/docs/sessoes/`. Um arquivo por sessão; nunca editar os antigos.

## Início de sessão

1. Listar `.claude/docs/sessoes/` e ler **o mais recente** (nome começa com a data; mesmo dia → maior sufixo).
2. Ler `.claude/docs/pendencias.md`. Se divergir do relatório, `pendencias.md` vale.
3. `git log --oneline -5` e `git status` para ver o que mudou depois do relatório.
4. Responder em 3–5 linhas: onde paramos, próximo passo sugerido, pendências que dependem do usuário. Sem repetir o relatório.

## Fim de sessão

Criar `.claude/docs/sessoes/AAAA-MM-DD_<resumo-em-kebab-case>.md` (ex.: `2026-10-05_onda1-auth-e-modelagem.md`). Mesmo dia → sufixo `-2`, `-3`.

Atualizar `.claude/docs/pendencias.md` (remover o resolvido, incluir o que surgiu). **Não commitar** (mandamento do `CLAUDE.md`).

### Formato (otimizado para leitura por IA)

Só as seções com conteúdo. Frases curtas, tabelas, caminhos exatos, sem narrativa.

```markdown
# Sessão AAAA-MM-DD — <título curto>

## Estado ao fim da sessão
- branch, último commit, working tree limpo ou não
- status de build / lint / testes
- etapa concluída e próximo passo natural

## Regras de trabalho combinadas
(só as novas ou reafirmadas nesta sessão)

## Documentos criados/alterados
| Arquivo | Conteúdo |

## Decisões tomadas
(ID da decisão + uma linha)

## Código entregue
| Story | Arquivos principais |
+ contratos/APIs que as próximas etapas vão usar

## Achados de segurança
| Severidade | Achado | Encaminhamento |

## Pendências do usuário (ações manuais)
(numeradas, em ordem de execução)

## Pendências de decisão
| ID | Assunto | Trava |

## Pendências técnicas menores
```

Regras:

- Fato verificado ≠ suposição: o que não foi testado é dito explicitamente.
- Nunca incluir valores de chaves, tokens ou dados pessoais.
- Referenciar decisões e stories por ID em vez de reexplicar.
