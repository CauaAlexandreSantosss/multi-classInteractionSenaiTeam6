# Arquitetura

```
Frontend (web)  --HTTP/JSON-->  ASP.NET Core Web API (C#)  -->  Banco de dados (PostgreSQL ou SQL Server)
```

Decisões:
- API REST separada do frontend (sem MVC/Razor Pages).
- Monorepo: frontend, backend, banco e docs no mesmo repositório.
- .NET 10 LTS.
- Vídeos por URL externa na fase 1 (não armazenar vídeo no banco).
