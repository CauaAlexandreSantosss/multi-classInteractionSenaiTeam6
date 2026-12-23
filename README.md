# 🎬 SENAIFlix

### Plataforma de Streaming Educacional

O SENAIFlix é um projeto de integração entre turmas do SENAI que simula uma plataforma de streaming, reunindo desenvolvimento frontend, backend e banco de dados. Usa arquitetura cliente-servidor com comunicação via API REST.

---

## 📌 Sobre o projeto

Aplicação web inspirada nas principais plataformas de streaming: o usuário explora um catálogo de filmes e séries, vê detalhes dos conteúdos e organiza suas listas pessoais. Finalidade educacional.

## 🎯 Objetivos

- Desenvolver uma aplicação web integrada.
- Aplicar conceitos de arquitetura cliente-servidor.
- Construir uma API REST com C#.
- Implementar persistência de dados.
- Desenvolver uma interface responsiva.
- Trabalhar com Git e GitHub em equipe.

## 🛠️ Tecnologias

**Backend:** C#, ASP.NET Core Web API (.NET 10), Entity Framework Core
**Frontend:** _[definir]_
**Banco de dados:** _[PostgreSQL ou SQL Server]_
**Ferramentas:** Visual Studio, VS Code, Git, GitHub, Figma, Docker

## 🏗️ Arquitetura

1. **Frontend:** interface e interação com o usuário.
2. **Backend:** regras de negócio e API REST.
3. **Banco de dados:** armazenamento e gerenciamento das informações.

## 📂 Estrutura

```text
SENAIFlix/
├── SENAIFlix.slnx
├── backend/
│   ├── SENAIFlix.API/
│   └── SENAIFlix.Tests/
├── frontend/
├── database/
│   ├── diagram/
│   ├── scripts/
│   └── seeds/
├── docs/
├── docker-compose.yml
├── .env.example
└── README.md
```

## 🚀 Como executar

### Pré-requisitos
- .NET 10 SDK
- Git
- Docker (para o banco)
- Node.js (para o frontend)

### Banco de dados
```bash
cp .env.example .env
docker compose up -d
```

### Backend
```bash
cd backend/SENAIFlix.API
dotnet restore
dotnet run
```
Contrato OpenAPI (em desenvolvimento): `/openapi/v1.json`

### Frontend
```bash
cd frontend
npm install
npm run dev
```

## 📚 Documentação

- [Arquitetura](docs/architecture/)
- [Contrato da API](docs/api/contrato-api.md)
- [Modelagem do banco](docs/database/)
- [Protótipo Figma](docs/design/)
- [Como contribuir](docs/CONTRIBUTING.md)

## 🗺️ Fases

1. **MVP:** cadastro/login, catálogo, busca, gêneros, detalhes, reprodução por URL externa.
2. **Experiência:** minha lista, histórico, perfis, séries/temporadas/episódios.
3. **Avançado:** painel admin, upload de mídia, testes automatizados.

## 👥 Equipe

| Integrante | Responsabilidade |
|---|---|
| caua santos | Backend |
| Vinícius Mendes | Backend |
| Criis Faria | Backend |
| Ruthben Ferdinand | Backend |
| Hebert Silva | Frontend |
| Vitor Araujo | Frontend |
| Vini Souza | Banco de dados |
| Vini | Banco de dados |

## 📄 Licença

Projeto desenvolvido para fins educacionais no SENAI.
# multi-classInteractionSenaiTeam6
