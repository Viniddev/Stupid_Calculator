# Publicando a Stupid Calculator no Railway (passo a passo)

> Leia com calma, de cima para baixo. Não precisa fazer nada hoje: é só para você entender o caminho.
> O painel do Railway muda de vez em quando. Se um botão tiver outro nome, procure o parecido.

---

## 0. A ideia em 30 segundos

Publicar é colocar o seu app num computador que fica ligado 24h, com um endereço na internet (`https://...`).

O Railway é esse computador. A gente vai criar **4 "serviços"** dentro de **1 projeto** do Railway:

| # | Serviço | O que é | Fica público? |
|---|---|---|---|
| 1 | **rabbitmq** | a fila | **Não** (só os outros serviços enxergam) |
| 2 | **enqueue** | API de enfileiramento | Sim |
| 3 | **websocket** | API de notificação (SignalR) | Sim |
| 4 | **front** | a tela (Next.js) | Sim |

Cada serviço público ganha um endereço do tipo `https://enqueue-production-xxxx.up.railway.app`.
O Railway coloca o HTTPS (cadeado) sozinho.

---

## 1. O que precisa estar pronto no código ANTES (o Claude faz isso com você)

Isso **não** é feito no Railway, é no código. Sem isso o deploy não funciona:

- [ ] **Ajuste do footer** (você falou que quer fazer antes).
- [ ] **Dockerfile da API de notificação.** Hoje só a API de enfileiramento tem. A de notificação precisa de um igual.
- [ ] **`AllowedHosts` da API de enfileiramento.** Hoje está `localhost;127.0.0.1`, então em produção ela recusaria o endereço do Railway (erro 400). Vai virar uma variável de ambiente.
- [ ] **Rate limiting atrás de proxy (`ForwardedHeaders`).** Não achei isso configurado. Sem isso, o Railway faz todo mundo parecer o mesmo IP, e o limite de requisições bloqueia todos de uma vez. É uma questão de segurança.
- [ ] **Porta.** O container .NET escuta na porta `8080`. A gente avisa o Railway disso (passo 5).

Por mexer em código, isso passa pelo fluxo normal (plano → parecer do tech-lead → seu OK).

---

## 2. Antes de abrir o Railway

1. Tenha o código no **GitHub** (o repositório precisa estar lá; o Railway lê de lá).
2. Faça o **commit e push** de tudo, inclusive o ajuste do footer.
3. Crie uma conta em **https://railway.com** (dá para entrar com o GitHub).
4. Coloque um cartão ou use o crédito de teste. Confira o preço atual no site, mas costuma ficar em torno de 5 dólares por mês neste tamanho de projeto.

---

## 3. Criar o projeto e a fila (RabbitMQ)

1. No Railway: **New Project** → **Empty Project**.
2. Dentro do projeto: **+ New** (ou **Create**) → **Template** → pesquise **RabbitMQ** → escolha e confirme.
3. Quando terminar de subir, clique no serviço **RabbitMQ** → aba **Variables**. Anote (num bloco de notas, nunca no git):
   - o **usuário** e a **senha** do RabbitMQ;
   - o **nome interno** do serviço na rede privada. Normalmente é `rabbitmq.railway.internal`. Confira na aba **Settings → Networking → Private Networking**.
4. **Não gere domínio público** para o RabbitMQ. Ele só conversa por dentro.
5. Confira se ele tem um **Volume** (disco). Sem volume, a fila some quando o serviço reinicia. Se o template não criou: botão direito no serviço → **Attach Volume** → caminho `/var/lib/rabbitmq`.

> A API vai falar com ele pela porta `5672`.
> Usuário e senha **não** são os do `guest`. O projeto exige isso.

---

## 4. Subir a API de enfileiramento (enqueue)

1. **+ New** → **GitHub Repo** → escolha o repositório.
2. Abra o serviço criado → **Settings**:
   - **Root Directory**: `dotnet-back-end-enqueue`
     (o Dockerfile copia `Enqueue.Api/...`, então a pasta de contexto precisa ser essa)
   - **Dockerfile Path**: `Enqueue.Api/Dockerfile`
   - Renomeie o serviço para `enqueue`.
3. Aba **Variables**, crie (o `__` com dois sublinhados é o jeito do .NET de dizer "dentro de"):

   | Nome | Valor |
   |---|---|
   | `RabbitMq__Host` | nome interno do RabbitMQ (ex.: `rabbitmq.railway.internal`) |
   | `RabbitMq__Porta` | `5672` |
   | `RabbitMq__Usuario` | usuário do passo 3 |
   | `RabbitMq__Senha` | senha do passo 3 |
   | `FrontEndUrl` | endereço do front (você só sabe no passo 6; deixe para depois) |
   | `AllowedHosts` | endereço da própria API, sem `https://` (veja passo 5) |
   | `PORT` | `8080` |

4. Confira os nomes exatos das chaves de RabbitMQ em `dotnet-back-end-enqueue/Enqueue.Domain/ViewModel/Request/OpcoesDoRabbitMq.cs`. O Claude confirma isso com você na hora.

---

## 5. Dar um endereço público para a API de enfileiramento

1. Serviço `enqueue` → **Settings → Networking** → **Generate Domain**.
2. Se ele perguntar a porta, digite `8080`.
3. Copie o endereço gerado (ex.: `enqueue-production-ab12.up.railway.app`).
4. Volte em **Variables** e ponha esse endereço (sem `https://`) em `AllowedHosts`.
5. Teste no navegador: `https://SEU-ENDERECO/swagger` (se o Swagger estiver ligado em produção) ou veja a aba **Deployments → Logs** para checar se subiu sem erro.

---

## 6. Subir a API de notificação (websocket)

Mesmo caminho do passo 4 e 5, com estas diferenças:

1. **Root Directory**: `dotnet-back-end-websocket` e o caminho do Dockerfile dela (depende do Dockerfile que vamos criar).
2. Variáveis: as mesmas de RabbitMQ (`RabbitMq__Host`, `__Porta`, `__Usuario`, `__Senha`), mais `FrontEndUrl` e `PORT`.
3. **Gere o domínio público** também (porta `8080`).
4. ⚠️ **Mantenha UMA réplica só.** Em **Settings**, não aumente "replicas". O histórico fica na memória e o SignalR não tem backplane: com 2 réplicas, o front pode conectar numa e receber estados da outra.
5. ⚠️ **Não ative "serverless / sleep when idle".** Se o serviço dormir, para de consumir a fila e derruba as conexões.

---

## 7. Subir o front

1. **+ New** → **GitHub Repo** → o mesmo repositório (será outro serviço).
2. **Settings** → **Root Directory**: `react-front-end-stupid-calculator`.
   O Railway detecta que é Next.js e faz o build sozinho. Não precisa de Dockerfile.
3. **Variables**:

   | Nome | Valor |
   |---|---|
   | `NEXT_PUBLIC_URL_API_ENFILEIRAMENTO` | `https://` + endereço público do `enqueue` |
   | `NEXT_PUBLIC_URL_HUB_CALCULOS` | `https://` + endereço público do `websocket` + `/hubs/calculos` |

   ⚠️ Variável `NEXT_PUBLIC_...` é "gravada" **na hora do build**. Se você mudar o valor depois, precisa mandar **Redeploy** do front para valer.
   ⚠️ Nunca ponha segredo em `NEXT_PUBLIC_...`: qualquer pessoa vê no navegador.
4. **Generate Domain** para o front. Esse é o endereço que você divulga.

---

## 8. Fechar o ciclo (CORS)

Agora você já sabe o endereço do front. Volte nos serviços `enqueue` e `websocket` e preencha:

- `FrontEndUrl` = `https://` + endereço do front (sem barra no final).

Isso libera o front a falar com as APIs. Se ficar errado, o navegador mostra erro de CORS no console. Salvar a variável faz o Railway reiniciar o serviço sozinho.

---

## 9. Testando de ponta a ponta

1. Abra o endereço do front.
2. Digite dois números e peça a soma.
3. A linha do tempo deve passar por: `Requested` → `Queued` → `Processing` → `Completed`.

Se não andar, olhe os **Logs** (aba Deployments de cada serviço), nesta ordem:

| Sintoma | Provável causa |
|---|---|
| Erro CORS no console do navegador | `FrontEndUrl` errado ou com `/` no final |
| API responde 400 "Bad Host" | `AllowedHosts` sem o endereço do Railway |
| Fica em `Requested` e não anda | API de notificação não conectou no RabbitMQ (host, usuário ou senha) |
| Front chama `localhost` | variáveis `NEXT_PUBLIC_...` faltando; precisa de Redeploy |
| Tudo "bloqueado" por excesso de requisições | `ForwardedHeaders` não configurado |

---

## 10. Cuidados que valem sempre

- **Segredo nunca no git**: usuário e senha do RabbitMQ só no painel do Railway.
- **Não exponha o RabbitMQ** na internet (sem domínio público, sem porta TCP pública).
- Ative o **deploy automático** (padrão): cada `push` na `main` publica de novo. Se não quiser isso, desligue em **Settings → Source**.
- Acompanhe o **custo** na aba de uso do projeto nos primeiros dias.
- Para desfazer tudo: apague o projeto no Railway e a cobrança para.

---

## Resumo do caminho

1. Ajustar footer + deixar o código pronto (Dockerfile da notificação, `AllowedHosts`, `ForwardedHeaders`).
2. Push no GitHub.
3. Railway: projeto → RabbitMQ → `enqueue` → `websocket` → front.
4. Preencher `FrontEndUrl` nas duas APIs.
5. Testar.
