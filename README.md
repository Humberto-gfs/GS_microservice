# PromptApi

API para gerenciamento e versionamento de *Prompts* utilizados em modelos de IA, utilizando ASP.NET Core, Dapper e SQLite (arquivo local).

## Cenário

Sua empresa está desenvolvendo modelos de IA e precisa de um sistema para versionar, rastrear e gerenciar diferentes versões de prompts usados no treinamento.

Cada registro de `Prompt` representa uma versão específica de prompt associada a um modelo de IA.

## Branches

- feature/modelagem-dominio
- feature/implementacao-core
- feature/validacoes-melhorias

## Execução

1. A connection string já está configurada para usar um arquivo SQLite local (`prompts.db`) em `appsettings.json`.

2. Ao subir a aplicação (`dotnet run` ou F5 no Visual Studio), a tabela `Prompts` é criada automaticamente se não existir.

3. Use o Swagger para testar os endpoints:

- GET /api/prompts/db-check
- GET /api/prompts
- GET /api/prompts/{id}
- POST /api/prompts
- PUT /api/prompts/{id}
- DELETE /api/prompts/{id}
