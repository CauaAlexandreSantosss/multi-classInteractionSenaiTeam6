# Banco de dados

- `diagram/`  → DER / modelagem
- `scripts/`  → scripts SQL de criação
- `seeds/`    → dados iniciais

O banco roda em container (ver `docker-compose.yml` na raiz). Esta pasta NÃO guarda o arquivo do banco.

**Regra:** uma única pessoa cria e aplica as migrations, para evitar conflitos.
