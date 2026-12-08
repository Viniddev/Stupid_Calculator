# RabbitMQ local

Como subir o broker e criar os usuários no ambiente de desenvolvimento. Topologia e contrato estão em [`mensageria.md`](../mensageria.md).

## Não use o `docker run` dos tutoriais

O comando dos tutoriais oficiais (`docker run -d -it --rm --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:4-management`) é só para teste rápido:

| Problema | Consequência |
|---|---|
| Usuário padrão `guest`/`guest`, liberado pela imagem para conexões externas | Qualquer um que alcance a porta entra como administrador |
| `-p 5672:5672` publica em todas as interfaces | O broker fica acessível pela rede local, não só pela máquina |
| `--rm` e nenhum volume | Usuários e filas somem quando o container para |

O `docker-compose.yml` da raiz resolve os três: portas só em `127.0.0.1`, usuário vindo do `.env` e dados no volume `dados-do-rabbitmq`.

Se um container do tutorial estiver rodando, pare-o antes, ou a porta 5672 fica ocupada:

```bash
docker stop rabbitmq
```

## Usuários

| Usuário | Para quê | Tags | Onde fica a senha |
|---|---|---|---|
| Administrador | Só o painel `http://localhost:15672` | `administrator` (criado pelo compose) | `.env` da raiz |
| `calculadora` | As duas APIs publicam e consomem com ele | nenhuma | `dotnet user-secrets` de cada API |

As APIs não usam o administrador: se a senha delas vazar, quem a tiver não consegue criar usuários nem mudar permissões.

Gere senhas fortes, uma para cada usuário:

```bash
openssl rand -hex 24
```

## Passo a passo

Os comandos rodam na raiz do repositório, salvo indicação.

### 1. Criar o `.env`

```bash
cp env.example .env
```

Preencha `RABBITMQ_USUARIO` (qualquer nome menos `guest`) e `RABBITMQ_SENHA`. O `.env` está no `.gitignore` e nunca é versionado.

### 2. Subir o broker

```bash
docker compose up -d rabbitmq
docker compose ps
```

Espere o status `healthy`. Na primeira subida o RabbitMQ cria o administrador a partir do `.env`.

> O administrador só é criado quando o volume está vazio. Alterar o `.env` depois não muda nada: troque a senha com `docker compose exec rabbitmq rabbitmqctl change_password <usuario>` ou recrie tudo com `docker compose down -v`, que apaga os dados do broker.

### 3. Criar o usuário da aplicação

Pelo painel, entrando com o administrador:

1. **Admin** → **Add a user**.
2. Username `calculadora`, a senha gerada e **Tags vazio**.
3. **Add user**.
4. Clique em `calculadora` → **Permissions**: virtual host `/`, os três campos com `.*` → **Set permission**.

Ou pela linha de comando (a senha é pedida no terminal e não fica no histórico do shell):

```bash
docker compose exec rabbitmq rabbitmqctl add_user calculadora
docker compose exec rabbitmq rabbitmqctl set_permissions -p / calculadora ".*" ".*" ".*"
```

As permissões `.*` no vhost `/` são amplas de propósito: restringi-las por regex exige liberar também os recursos internos que a fila padrão e o AMQP 1.0 usam. Fica como endurecimento futuro.

### 4. Guardar as credenciais nas APIs

Em `dotnet-back-end-enqueue/`:

```bash
dotnet user-secrets set "RabbitMq:Usuario" "calculadora" --project Enqueue.Api
dotnet user-secrets set "RabbitMq:Senha" "<senha do calculadora>" --project Enqueue.Api
```

A API de notificação recebe as mesmas chaves no user-secrets dela. No container, as chaves chegam por variável de ambiente (`RabbitMq__Usuario`, `RabbitMq__Senha`). Host e porta não são segredo e ficam no `appsettings.json`.

## Dia a dia

| Ação | Comando |
|---|---|
| Subir | `docker compose up -d rabbitmq` |
| Parar sem perder dados | `docker compose stop rabbitmq` |
| Ver logs | `docker compose logs -f rabbitmq` |
| Apagar tudo, inclusive usuários e filas | `docker compose down -v` |
