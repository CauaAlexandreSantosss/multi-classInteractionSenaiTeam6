# Contrato da API — SENAIFlix v1

Base: `/api/v1`

## Endpoints

| Método | Endpoint | Função | Fase |
|---|---|---|---|
| POST | `/auth/register` | Cadastro | 1 |
| POST | `/auth/login` | Login | 1 |
| GET | `/movies` | Listar filmes | 1 |
| GET | `/movies/{id}` | Detalhes do filme | 1 |
| GET | `/series` | Listar séries | 2 |
| GET | `/genres` | Listar gêneros | 1 |
| GET | `/users/{id}/watchlist` | Minha lista | 2 |
| POST | `/users/{id}/watchlist` | Adicionar à lista | 2 |
| DELETE | `/users/{id}/watchlist/{movieId}` | Remover da lista | 2 |

## GET /api/v1/movies

```json
{
  "items": [
    {
      "id": 1,
      "title": "Interestelar",
      "description": "Uma equipe explora o espaço.",
      "posterUrl": "https://exemplo.com/poster.jpg",
      "releaseYear": 2014,
      "durationMinutes": 169,
      "genre": "Ficção científica"
    }
  ],
  "total": 1
}
```

> Qualquer mudança neste contrato deve ser comunicada a frontend e banco ANTES de implementar.
