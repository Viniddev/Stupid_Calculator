---
name: quebra-user-stories
description: Passo a passo do analista-po para transformar qualquer demanda que altere código em um plano de ação com user stories pequenas, atribuídas a agentes específicos, que segue para avaliação do tech-lead e aprovação do usuário. Use sempre que o analista-po for acionado.
---

# Quebra de user stories

## Quando usar

Toda demanda que altera código — feature, correção ou ajuste — sempre via `analista-po`, como primeiro passo do **Fluxo de trabalho** do `CLAUDE.md`. Demandas pequenas geram planos pequenos (às vezes uma story de dev + uma de `qa-tester`), mas passam pelo mesmo fluxo.

## Passo a passo

1. **Ler contexto**: `CLAUDE.md` e o documento de regras de negócio (`docs/arquitetura.md`). Nunca proponha story que contradiga decisão registrada sem sinalizar o conflito.

2. **Identificar as frentes da feature**:
   - Servidor .NET: APIs, mensageria, SignalR (`dev-backend`)
   - Web (`dev-frontend`)
   - Regras de acesso/dados (`seguranca`)
   - Testes de regra de negócio (`qa-tester`)

   Nem toda feature toca todas — tela puramente visual pode não precisar de `dev-backend`.

3. **Escrever cada story** no template abaixo.

4. **Ordenar por dependência real**: UI que consome um contrato depende da story que cria o contrato.

5. **Gerar stories companheiras automaticamente**:
   - Cria/altera dado persistido, regra de acesso, campo exposto ou superfície pública → story de revisão para `seguranca`.
   - **Toda** story que altera código (back, front ou mobile) → story de teste para `qa-tester`, sem exceção, mesmo que o usuário não tenha pedido testes. Critério de aceite: cobertura ≥ 80% no projeto afetado; testes de front em `Testes/` com Vitest.

6. **Enviar o plano ao `tech-lead`** para parecer. O plano + parecer vão para o usuário.

7. **Só após o OK final do usuário**, registrar como tarefas na task list (uma por story, agente sugerido na descrição). Com agent teams ativo, essa lista é a fila que os teammates consomem.

## Template

```
### [US-XX] Título curto

**Como** <tipo de usuário>
**quero** <ação>
**para** <benefício>

**Critérios de aceite:**
- ...

**Agente sugerido:** dev-backend | dev-frontend | seguranca | qa-tester
**Depende de:** US-YY (se houver)
**Arquivos/áreas tocados:** <para evitar dois teammates no mesmo arquivo>
**Complexidade:** P / M / G
```

Prefixos de ID: `ENF-` (enfileiramento), `NOT-` (notificação), `WEB-` (front), `INF-` (infraestrutura). Stories salvas em `.claude/docs/userstorys/`.

## O que evitar

- Story grande demais ("implementar o mapa inteiro") — quebre até caber numa sessão focada.
- Misturar duas frentes na mesma story.
- Duas stories paralelas editando o mesmo arquivo.
- Assumir decisão de produto não dada — pergunte antes.
