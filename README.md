# EF Core: anotações de estudo

Projeto console em **.NET 8 + Entity Framework Core 8 + SQL Server** com exemplos práticos de mapeamento, migrations e CRUD.
A teoria fica em `docs/`, e o código em `EntityFramework/Curso/` mostra cada conceito na prática.

## Consulta rápida

| # | Tema | O que tem lá |
|---|------|--------------|
| 1 | [Conceitos](docs/01-conceitos.md) | ORM, Code First × Database First, DbContext, migrations |
| 2 | [Instalação e CLI](docs/02-instalacao-e-cli.md) | Pacotes NuGet e **cola de comandos** `dotnet` / `dotnet ef` |
| 3 | [DbContext](docs/03-dbcontext.md) | Connection string, log, retry, tabela de histórico, aplicar configurações |
| 4 | [Mapeamento](docs/04-mapeamento.md) | Data Annotations × Fluent API, tipos de coluna, enums, defaults, índice, relacionamentos |
| 5 | [Migrations](docs/05-migrations.md) | Up/Down, gerar script, script idempotente, aplicar via código |
| 6 | [CRUD](docs/06-crud.md) | Inserir, consultar, `Include`, atualizar (conectado × desconectado), remover |

## Onde está cada coisa no código

```
EntityFramework/Curso/CursoEFCore/
├─ Program.cs                  → exemplos de CRUD ............ docs/06-crud.md
├─ Data/
│  ├─ ApplicationContext.cs    → DbContext ................... docs/03-dbcontext.md
│  └─ Configurations/*.cs      → Fluent API .................. docs/04-mapeamento.md
├─ Domain/*.cs                 → entidades (Cliente usa Data Annotations)
├─ ValueObjects/*.cs           → enums (StatusPedido, TipoFrete, TipoProduto)
├─ Migrations/                 → gerado pelo dotnet ef ....... docs/05-migrations.md
├─ PrimeiraMigracao.sql        → script normal
└─ Idempotente.sql             → script com IF NOT EXISTS
```

## Como rodar

1. Ajuste a connection string em `Data/ApplicationContext.cs` (o `Data source` aponta para a máquina onde o curso foi feito).
2. Crie o banco: `dotnet ef database update -p EntityFramework/Curso/CursoEFCore/CursoEFCore.csproj`
3. Em `Program.cs`, descomente o método que quer testar dentro do `Main` e rode o projeto.
