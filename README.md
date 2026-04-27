# FutebolAPI

API para gerenciar times e jogadores de futebol, feita com ASP.NET Core e SQLite.

## Como rodar

```bash
dotnet restore
dotnet ef database update
dotnet run
```

A API vai rodar em `http://localhost:5000`. 

## Endpoints

### Times

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | /api/times | Lista todos os times |
| GET | /api/times/{id} | Busca um time pelo ID |
| GET | /api/times/{id}/jogadores | Lista os jogadores de um time |
| GET | /api/times/{id}/status | Mostra se o elenco está completo ou não |
| POST | /api/times | Cadastra um novo time |
| PUT | /api/times/{id} | Atualiza um time |
| DELETE | /api/times/{id} | Deleta um time |

### Jogadores

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | /api/jogadores | Lista todos os jogadores |
| GET | /api/jogadores/{id} | Busca um jogador pelo ID |
| GET | /api/jogadores/{id}/status | Mostra se o jogador está disponível ou lesionado |
| POST | /api/jogadores | Cadastra um novo jogador |
| PUT | /api/jogadores/{id} | Atualiza um jogador |
| DELETE | /api/jogadores/{id} | Deleta um jogador |

