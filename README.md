# Godzilla Local Filmes

API REST para a locadora que só aluga filme da saga Gojira. A regra da casa é uma só: cada cliente
mantém no máximo um aluguel ativo por vez.

Construída em .NET 10 com Clean Architecture, EF Core sobre SQLite e autenticação via JWT.

## O que você precisa

- [.NET SDK 10.0](https://dotnet.microsoft.com/download)
- A ferramenta `dotnet-ef`, se ainda não tiver:

```bash
dotnet tool install --global dotnet-ef
```

## Subindo o projeto

Clone e entre na pasta:

```bash
git clone https://github.com/IghorDrummond/GODZILLA_LOCADORA.git
cd GODZILLA_LOCADORA
```

Restaure os pacotes:

```bash
dotnet restore
```

Crie o banco. As migrations já trazem o catálogo de filmes e o usuário administrador:

```bash
dotnet ef database update -p src/Godzilla.Infrastructure -s src/Godzilla.Api
```

E suba:

```bash
dotnet run --project src/Godzilla.Api
```

A API responde em `http://localhost:5023` e a documentação interativa fica em
`http://localhost:5023/scalar/v1`.

Se precisar recomeçar do zero, apague o `src/Godzilla.Api/Connection.db` e rode o `database update`
de novo.

## Autenticação

Quase tudo que altera dado exige token. O catálogo de filmes é público, porque não faz sentido
obrigar login pra alguém ver o que a locadora tem.

Para obter um token, crie uma conta:

```http
POST /api/v1/usuario
Content-Type: application/json

{
  "nome": "Ighor",
  "email": "ighor@email.com",
  "senha": "Senha123"
}
```

Ou faça login em uma conta existente:

```http
POST /api/v1/auth/login
Content-Type: application/json

{
  "email": "ighor@email.com",
  "senha": "Senha123"
}
```

Os dois devolvem um token. Daí em diante, mande ele no header:

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

No Scalar tem um botão de autenticação no topo. Cola o token lá uma vez e todas as requisições
saem autenticadas.

> A senha precisa ter exatamente 8 caracteres. Ela nunca é guardada: o que vai pro banco é um
> hash HMACSHA512 com salt individual por usuário.

### Perfis

Existem dois: `Comum` e `Admin`. Quem se cadastra pela rota pública sempre nasce `Comum` —
não adianta mandar `"perfil": "Admin"` no corpo, o servidor ignora. Só um admin autenticado
consegue criar outro admin.

Já vem um administrador semeado no banco:

```
admin@godzilla.com
Admin123
```

Troque essa senha antes de colocar isso em qualquer lugar sério.

## Endpoints

### Autenticação

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/v1/auth/login` | público |

### Usuários

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/v1/usuario` | público |
| GET | `/api/v1/usuario/{pagina}` | Admin |
| GET | `/api/v1/usuario/{id}` | o próprio ou Admin |
| PUT | `/api/v1/usuario` | o próprio ou Admin |
| DELETE | `/api/v1/usuario/{id}` | o próprio ou Admin |

### Filmes

| Método | Rota | Acesso |
|---|---|---|
| GET | `/api/v1/filme/{pagina}` | público |
| GET | `/api/v1/filme/{id}` | público |
| GET | `/locadora/godzilla/{pesquisa}/{pagina?}` | público |
| POST | `/api/v1/filme` | Admin |
| PUT | `/api/v1/filme` | Admin |
| DELETE | `/api/v1/filme/{id}` | Admin |

A busca aceita parte do título. `/locadora/godzilla/kong` traz todo filme que tenha "kong" no nome.

### Locações

| Método | Rota | Acesso |
|---|---|---|
| POST | `/godzilla` | autenticado |
| PUT | `/api/v1/locacao/devolver` | autenticado |
| GET | `/api/v1/locacao/{pagina}` | Admin |
| GET | `/api/v1/locacao/{id}` | o dono ou Admin |

Alugar:

```http
POST /godzilla
Authorization: Bearer {token}

{
  "filmeId": "c8452a1c-047f-56a0-ae88-2f03a26acce0"
}
```

O `usuarioId` sai do token, não do corpo. Mesmo que você mande um id diferente ali, ele é
sobrescrito — senão daria pra alugar no nome dos outros.

Devolver:

```http
PUT /api/v1/locacao
Authorization: Bearer {token}

{
  "locacaoId": "...",
  "filmeId": "..."
}
```

## As regras

**Um aluguel por vez.** Tentar alugar um segundo filme com outro ainda em aberto devolve `403`.
Isso é garantido em dois lugares: uma checagem no serviço e um índice único filtrado no banco,
para o caso de duas requisições chegarem ao mesmo tempo.

**Só aluga o que tem em estoque.** Filme com estoque zerado também devolve `403`. O estoque cai
no aluguel e volta na devolução. A coluna é um token de concorrência, então dois clientes
disputando o último exemplar não conseguem levar os dois.

**Exclusão é lógica.** Nada some do banco de verdade, tudo tem a coluna `Excluido`.

Algumas respostas úteis pra testar: `401` sem token ou com credencial errada, `403` sem permissão
ou regra violada, `404` quando o recurso não existe, `409` cadastrando e-mail repetido.

Todas as respostas seguem o mesmo formato:

```json
{
  "error": false,
  "message": "Ok",
  "status": 200,
  "dados": { }
}
```

Erro nenhum escapa cru: um middleware global captura tudo, traduz para o status certo e devolve
nesse mesmo envelope.

## Como o projeto está organizado

```
src/
├── Godzilla.Api/              Controllers, middleware e configuração
├── Godzilla.Application/      Services e DTOs
├── Godzilla.Domain/           Entidades, enums, exceções e contratos
└── Godzilla.Infrastructure/   EF Core, repositórios, JWT e migrations
```

As dependências apontam sempre para o centro: `Api` → `Application` → `Domain`, e
`Infrastructure` → `Domain`. O domínio não conhece EF Core nem ASP.NET.

O catálogo de filmes e o admin ficam em `Infrastructure/Data/Seeds` e entram no banco pelas
migrations.

