# Regras de Segurança (gerais)

> ⛔ **INEGOCIÁVEL**
> - Quando segurança e simplicidade conflitarem, **segurança vence** — mas a implementação ainda deve ser a mais simples possível *dentro* do que é seguro.
> - Todo achado de segurança é **sempre reportado explicitamente**, mesmo fora do escopo da tarefa, mesmo em código adjacente.

Regras agnósticas de stack. As específicas de cada tecnologia ficam em
`rules/stacks/` (ex.: seção de segurança de `dotnet-api.md`,
`nextjs-react.md`). Trabalham em conjunto com a skill
`code-quality-guard`: aqui estão as práticas; lá está a obrigação de reportar.

## 1. Autenticação e Autorização

- Nunca confiar em dado enviado pelo client para decidir permissão (ex.: `isAdmin` no body). Autorização é sempre server-side, baseada em claims do token/sessão.
- Todo acesso a recurso por ID valida se o usuário autenticado tem permissão sobre **aquele** recurso, não só se está autenticado (evitar IDOR).
- Recurso público é marcado como público **explicitamente** — nunca por omissão. Omissão é erro de configuração.
- Senha nunca é armazenada/hasheada manualmente quando existe provedor de identidade cuidando disso.
- Mensagens de erro de login/cadastro/reset não revelam se um e-mail já está cadastrado (evitar enumeração de contas).
- Expiração de token/sessão é sempre verificada; não implementar refresh silencioso sem revalidar o usuário.

## 2. Validação de Input

- Todo input externo (body, query, headers, arquivos, payload do app) é não confiável até validado.
- Queries sempre parametrizadas — nunca concatenar valor de usuário em SQL, nem em scripts de seed/migração.
- Upload: validar extensão **e** conteúdo (magic bytes), limitar tamanho, nunca usar o nome enviado como path (path traversal).
- Validação de DTO/payload acontece **antes** de qualquer regra de negócio rodar.
- Validação no client é UX, não segurança — toda regra relevante é reforçada no servidor.
- Campos que representam confiança do sistema (score, status, contadores, timestamps de criação/expiração) são calculados/gravados só pelo servidor, nunca aceitos do client.

## 3. Exposição de Dados

- Respostas/documentos legíveis expõem só o necessário para a tela que os consome — nada de hash de senha, auditoria irrelevante, IDs internos de outros usuários, e-mail/telefone em dado público.
- Erros para o client são genéricos; stack trace, nome de tabela e versão de biblioteca vão só para log interno.
- Segredos (connection string, API keys, service accounts, keystores) nunca hardcoded nem versionados — sempre em variáveis de ambiente / arquivos fora do controle de versão.
- Logs não contêm tokens nem PII em texto puro; se precisar identificar, use ID interno.

## 4. Abuso e Rate Limiting

- Toda superfície pública ou sensível a abuso (login, cadastro, reset de senha, escrita pública) tem rate limiting. Essa análise é **obrigatória** em toda feature nova que exponha superfície pública.
- Ações comunitárias impedem autoconfirmação/autovoto quando isso afeta reputação ou ranking.

## 5. Dependências e Superfície de Ataque

- Não introduzir biblioteca nova para algo já coberto por dependência existente.
- Dependência realmente necessária: checar manutenção ativa e vulnerabilidades conhecidas antes de usar.

## 6. Ambientes e Dados

- Ambiente de desenvolvimento **nunca** aponta para recursos de produção.
- Nenhum script de seed/migração roda em produção sem revisão — trate scripts de teste como se fossem tocar produção um dia.
- Usuário de banco/serviço da aplicação segue o menor privilégio.
- Identificadores gerados no código merecem checagem extra (ex.: o bug clássico `new Guid()` gerando GUID vazio em vez de `Guid.NewGuid()`).

## 7. Específico do projeto

Não há login nem dados pessoais. As superfícies são anônimas e marcadas como públicas explicitamente.

- `CalculoId` é um GUID gerado no servidor; quem o conhece pode acompanhar o cálculo. Nunca listar ids.
- O hub valida o formato do `CalculoId` e permite um cálculo por conexão.
- Rate limiting no `POST /api/v1/agendar-calculo` e nas conexões do hub; limite de tamanho do corpo e das mensagens.
- CORS só para a origem do front, e `Origin` validado também no websocket.
- RabbitMQ sem o usuário `guest`; credenciais por variável de ambiente; portas publicadas só em `127.0.0.1`.
- Histórico em memória com validade e limite de itens.
- Mensagem consumida da fila é validada como qualquer input externo.
- `motivo` de falha enviado ao front é genérico.
