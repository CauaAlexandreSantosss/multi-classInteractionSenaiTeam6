# Como contribuir

## Branches
- `main`: estável, só recebe merge de `develop` testado
- `develop`: integração
- `feature/<area>-<nome>`: ex. `feature/backend-auth`, `feature/frontend-home`, `feature/database-schema`

## Regras
1. Ninguém faz commit direto na `main`.
2. Toda funcionalidade entra por Pull Request para `develop`.
3. Todo PR tem descrição do que mudou.
4. Mensagens de commit claras (ex.: `feat(backend): adiciona endpoint de filmes`).
5. Mudanças no banco são comunicadas ao backend.
6. O código precisa executar antes de ser integrado.
7. Outro integrante revisa o PR antes do merge.
8. Nunca versionar senhas, tokens ou `.env` reais.

## Quem mexe em quê
| Equipe | Pasta |
|---|---|
| Backend | `backend/` |
| Frontend | `frontend/` |
| Banco de dados | `database/` |
| Todos | `docs/` e `README.md` |
