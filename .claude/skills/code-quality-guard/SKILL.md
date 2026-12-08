---
name: code-quality-guard
description: Checklist obrigatório de qualidade aplicado SEMPRE que o Claude (ou qualquer agente/teammate) implementar, alterar ou revisar código — features, refatorações, correções, scripts, endpoints, componentes, regras de acesso. Cobre segurança, legibilidade e antipadrões, comparando contra .claude/rules/. Não é sob demanda — é um filtro sobre toda entrega de código. Segurança é sempre reportada.
---

# Code Quality Guard

> ⛔ **INEGOCIÁVEL**: qualquer violação real ou potencial de segurança encontrada — em código novo, em código existente que a tarefa tocou, ou em código adjacente visto de passagem — **é informada explicitamente na resposta**. Mesmo que a tarefa não tenha relação com segurança, a correção não caiba no escopo ou o risco pareça pequeno.

Esta skill não gera código. É a última passada de revisão antes de entregar
qualquer resposta com código. Se uma verificação falhar, **corrija antes de
responder** — não entregue e depois avise.

Aplique silenciosamente; só levante pontos quando houver algo relevante ou
quando precisar de decisão do usuário.

## Eixo 1 — Segurança (sempre reportado)

Gerais (qualquer stack):

- Expõe dado sensível (token, senha, PII, connection string, API key) em log, resposta, documento público ou commit?
- Input é validado/sanitizado antes de ir para SQL, filesystem ou renderização (SQL injection, XSS, path traversal)?
- Autenticação/autorização existente foi mantida? Falta alguma?
- Recurso acessado por ID valida posse (IDOR)?
- Campo de confiança (score, status, timestamp, permissão) vem do client em vez de ser calculado no servidor?
- Superfície pública nova sem rate limiting?
- Erro vaza stack trace ou detalhe interno?
- Dependência nova introduzida sem necessidade?

Por stack — confira também a seção de segurança da rule correspondente em `.claude/rules/stacks/`:

- **.NET**: endpoint sem `AllowAnonymous` explícito quando público; CORS `*`; retry paralelo ao Polly; `new Guid()` no lugar de `Guid.NewGuid()`.
- **Next.js**: `dangerouslySetInnerHTML` sem sanitização; redirect sem allowlist; segredo em `NEXT_PUBLIC_*`.
- **SignalR/RabbitMQ**: hub sem validação de `Origin`; credencial `guest` ou hardcoded; mensagem da fila usada sem validação.

Se houver risco real, não implemente a versão insegura "para entregar rápido" — proponha a versão segura como padrão.

## Eixo 2 — Legibilidade (reportado quando relevante)

- Nomes comunicam intenção sem comentário do "o quê". **Comentário inútil é proibido** (mandamento do `CLAUDE.md`).
- Métodos fazem uma coisa só — sem criar abstração desnecessária.
- Segue formatação e nomenclatura do restante do projeto.
- Fluxo de erro (early return, try/catch) não esconde a lógica principal em aninhamento profundo.

## Eixo 3 — Antipadrões (reportado quando relevante)

- Reinventa algo que já existe no projeto (retry, camada, componente, hook)?
- Acoplamento indevido entre camadas (endpoint ou hub com regra de negócio; handler usando implementação concreta; componente chamando HTTP direto)?
- Duplica lógica existente sem necessidade?
- Cria entidade/endpoint que duplica responsabilidade existente?
- Estado mutável compartilhado, singleton desnecessário, regra de negócio em DTO ou componente?
- Viola regra estrutural da stack?
  - **Back**: dependência entre camadas na direção errada; biblioteca de mediator; mais de uma classe/tipo por arquivo; regra de negócio fora do `Domain` ou método auxiliar acumulado no handler; dependência de classe concreta ou `new` de service; interface com muitos métodos.
  - **Front**: mais de um componente por arquivo; function, estilo inline, constante ou type declarados no `.tsx`; componente com props demais; estado compartilhado por prop drilling em vez de Redux.- Demanda de código sem testes, cobertura abaixo de 80% (front ou back) ou teste de front fora da pasta `Testes/`?
- No front: HTML não semântico (`div` clicável, heading fora de ordem, campo sem `label`)?

Se a correção de um antipadrão for grande o bastante para outra tarefa, não
expanda o escopo — mencione ao final como algo a considerar depois.

## Como reportar

Segurança sempre aparece. Legibilidade/antipadrão só se houver algo — sem
seção "tudo ok". Agrupe ao final:

```
**Pontos de atenção:**
- ⚠️ Segurança: ...
- Antipadrão: ...
```
