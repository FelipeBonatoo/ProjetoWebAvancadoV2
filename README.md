# Futebol API

API RESTful desenvolvida em **C# (ASP.NET Core 10)** para gerenciamento de times e jogadores de futebol. Utiliza **Entity Framework Core** com banco de dados **SQLite** e segue o padrão **Repository Pattern**.

---

## Como rodar o projeto

```bash
# Restaurar dependências
dotnet restore

# Compilar
dotnet build

# Rodar a API
dotnet run
```

A API será iniciada em `http://localhost:5070`.  
O **Swagger UI** estará disponível em `http://localhost:5070` (raiz).

> As migrations são aplicadas automaticamente na inicialização. O arquivo `Futebol.db` será criado na pasta do projeto.

---

## Enums disponíveis

**Campeonato:** `Libertadores`, `ChampionsLeague`, `Bundesliga`, `PremierLeague`

**Posição:** `Goleiro`, `Zagueiro`, `Lateral`, `Volante`, `Meia`, `Atacante`

---

## Endpoints

### Times — `/api/times`

| Método | Rota                      | Descrição                                  |
|--------|---------------------------|--------------------------------------------||
| GET    | /api/times                | Lista todos os times                       |
| GET    | /api/times/{id}           | Busca um time por ID                       |
| GET    | /api/times/{id}/jogadores | Lista jogadores do time                    |
| GET    | /api/times/{id}/status    | Retorna status e estatísticas do time      |
| POST   | /api/times                | Cria um novo time                          |
| PUT    | /api/times/{id}           | Atualiza um time existente                 |
| DELETE | /api/times/{id}           | Remove um time (e seus jogadores)          |

### Jogadores — `/api/jogadores`

| Método | Rota                  | Descrição                        |
|--------|-----------------------|----------------------------------|
| GET    | /api/jogadores        | Lista todos os jogadores         |
| GET    | /api/jogadores/{id}   | Busca um jogador por ID          |
| POST   | /api/jogadores        | Cria um novo jogador             |
| PUT    | /api/jogadores/{id}   | Atualiza um jogador existente    |
| DELETE | /api/jogadores/{id}   | Remove um jogador                |

---

## Exemplos de JSON

### POST /api/times — Criar Time

```json
{
  "nome": "Flamengo",
  "cidade": "Rio de Janeiro",
  "anoFundacao": 1895,
  "campeonato": "Libertadores"
}
```

### POST /api/jogadores — Criar Jogador

```json
{
  "nome": "Gabriel Barbosa",
  "posicao": "Atacante",
  "idade": 27,
  "timeId": 1
}
```

### GET /api/times/{id}/status — Exemplo de resposta

```json
{
  "timeId": 1,
  "numeroJogadores": 8,
  "status": "Incompleto"
}
```

---

## Regras de Negócio

- **Jogador** deve ter **no mínimo 16 anos** (retorna 400 se inválido)
- **Nome** é obrigatório em Times e Jogadores
- **Time** deve existir para vincular jogador
- Um **time pode ter no máximo 11 jogadores**
- Ao **deletar um Time**, todos os seus jogadores são removidos automaticamente (cascade delete)
- **Status do time**: "Completo" (11 jogadores) ou "Incompleto" (<11 jogadores)

---

## Tecnologias

- ASP.NET Core 10
- Entity Framework Core 10 + SQLite
- Swagger (Swashbuckle)
- Repository Pattern + Dependency Injection
