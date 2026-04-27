# Futebol API

API para gerenciar times e jogadores de futebol. Feita com ASP.NET Core 10, Entity Framework Core e SQLite.

## Rodando

```bash
dotnet restore
dotnet build
dotnet run
```

Sobe em `http://localhost:5070`.

---

## Endpoints

### Times `/api/times`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/times` | Lista todos os times |
| GET | `/api/times/{id}` | Busca por ID |
| GET | `/api/times/{id}/jogadores` | Jogadores do time |
| GET | `/api/times/{id}/status` | Status do time |
| POST | `/api/times` | Cria um time |
| PUT | `/api/times/{id}` | Atualiza um time |
| DELETE | `/api/times/{id}` | Remove um time e seus jogadores |

```json
// POST /api/times
{
  "nome": "Flamengo",
  "cidade": "Rio de Janeiro",
  "anoFundacao": 1895,
  "campeonato": "Libertadores"
}
```

---

### Jogadores `/api/jogadores`

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/jogadores` | Lista todos os jogadores |
| GET | `/api/jogadores/{id}` | Busca por ID |
| GET | `/api/jogadores/{id}/status` | Status do jogador |
| POST | `/api/jogadores` | Cria um jogador |
| PUT | `/api/jogadores/{id}` | Atualiza um jogador |
| DELETE | `/api/jogadores/{id}` | Remove um jogador |

```json
// POST /api/jogadores
{
  "nome": "Gabriel Barbosa",
  "posicao": "Atacante",
  "idade": 27,
  "timeId": 1,
  "isLesionado": false,
  "isTitular": true
}
```

---

## Enums

| Campo | Valores |
|-------|---------|
| `campeonato` | `Libertadores`, `ChampionsLeague`, `Bundesliga`, `PremierLeague` |
| `posicao` | `Goleiro`, `Zagueiro`, `Lateral`, `Volante`, `Meia`, `Atacante` |

---

## Regras

- Jogador precisa ter pelo menos 16 anos
- Time suporta no máximo 11 jogadores
- Status do time: `Completo` (11 jogadores) ou `Incompleto`
- Status do jogador: `Indisponível (Lesionado)`, `Disponível (Titular)` ou `Disponível (Reserva)`
- Deletar um time remove todos os seus jogadores
