# Gerenciador de Tarefas

Aplicação web em ASP.NET Core MVC para organizar tarefas com prazo: criar, editar, concluir, reabrir e excluir, com destaque para o que está atrasado.

![Lista de tarefas](docs/tarefas.png)

**Stack:** C# · .NET 8 · ASP.NET Core MVC · Entity Framework Core · SQLite · xUnit · Docker · GitHub Actions

## Funcionalidades

- Filtros de pendentes, concluídas e todas; pendentes ordenadas pelo prazo mais próximo
- Tarefas com prazo vencido marcadas como atrasadas
- Concluir ou reabrir com um clique
- Validação de título e tamanho dos campos, com mensagens em português
- Formulários protegidos contra CSRF (anti-forgery token) e campos aceitos explicitamente (`[Bind]`)
- Banco criado e atualizado automaticamente pelas migrações ao iniciar

## Rodando

```bash
cd gerenciadorTarefas
dotnet run
```

Com Docker:

```bash
docker build -t gerenciador-tarefas .
docker run -p 8080:8080 -v tarefas:/data gerenciador-tarefas
```

Acesse http://localhost:8080/Task. A conexão fica em `ConnectionStrings:DefaultConnection` (`appsettings.json` ou variável `ConnectionStrings__DefaultConnection`).

## Testes

```bash
dotnet test
```

Os testes usam o provedor em memória do EF Core e cobrem criação, validação, filtros e ordenação, concluir e reabrir, edição sem alterar a data de criação, exclusão e respostas 404.

## Estrutura

```
gerenciadorTarefas/
  Controllers/   TaskController (CRUD e conclusão)
  Models/        entidade Tarefas e DbContext
  Migrations/    migrações do EF Core
  Views/Task/    lista, formulário compartilhado, criação, edição e exclusão
tests/           testes com xUnit
```
