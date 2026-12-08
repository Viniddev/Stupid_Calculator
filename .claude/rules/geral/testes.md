# Testes (gerais)

> ⛔ **INEGOCIÁVEL**
> - **Toda demanda que altera código sai com testes** — o `qa-tester` atua sempre, mesmo que o usuário não peça.
> - **Cobertura mínima de 80%** (linhas, funções, branches, statements) **no front e no back**. Demanda que deixa a cobertura abaixo disso não está pronta.
> - **Testes de front-end ficam na pasta `Testes/` na raiz do projeto front.**
> - Teste unitário nunca bate em infraestrutura real (RabbitMQ, banco, API externa).

Ferramentas e convenções por stack: `rules/stacks/xunit.md`, `rules/stacks/vitest.md`.

## Escopo desta fase

Integração com RabbitMQ real e e2e ficam para depois.

Regras de negócio que **sempre** precisam de teste neste projeto:

- transições de status (ordem válida; transição inválida é recusada);
- soma, incluindo os limites de inteiro de 32 bits e o estouro levando a `Failed`;
- validação do pedido (campo ausente não vira zero);
- ack só após o processamento; nack sem reenfileirar em erro inesperado;
- contrato da mensagem nos dois backs (JSON de `docs/mensageria.md`);
- mediator próprio (resolução de handler, pipeline, request sem handler);
- histórico enviado na entrada no grupo, depois de entrar;
- linha do tempo do front sem duplicar nem regredir estado.

## Antes de escrever

- Leia os testes existentes da mesma classe/feature e siga o padrão (biblioteca de mock, nomes, estrutura).
- Não crie abordagem nova de teste se já existe uma.
- Se o código de produção não permite injetar/mockar a dependência, a extração (interface/repository) vem **antes** do teste — não force teste sobre UI para validar regra de negócio.

## Estrutura

- Arrange / Act / Assert.
- Um comportamento por teste; não valide cenários independentes no mesmo método.
- Nome descreve o cenário e o resultado esperado, nunca "teste 1".

## Cenários a avaliar ao alterar regra de negócio

- sucesso;
- inválido;
- exceções esperadas;
- nulos, quando aplicável;
- **limites exatos** (ex.: 59min59s vs 60min01s);
- regressão do comportamento anterior.

## Mocking e Assertions

- Mocke só dependências externas; não mocke classe simples sem necessidade.
- Valide comportamento, não implementação interna.
- Asserts específicos (status, valores, chamadas importantes) — nunca só "não é nulo" quando existem dados relevantes.

## Execução

- Rode os testes relacionados após a alteração.
- Se falhar, investigue se a causa é a alteração ou problema pré-existente.
- Rode com cobertura e confirme o mínimo de 80% em cada projeto (front e back).
- Informe quais testes rodaram, o resultado e a cobertura antes → depois.
- Não escreva teste vazio ou só para inflar cobertura — cada teste valida um comportamento real.
