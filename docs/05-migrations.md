# 5. Migrations

[← Índice](../README.md) · Código: [`Migrations/`](../EntityFramework/Curso/CursoEFCore/Migrations)

Migrations versionam o modelo de dados. Cada `migrations add` compara as classes com o último snapshot e gera o código da diferença.

## Fluxo

```mermaid
flowchart LR
    A[Altera as classes / Configurations] --> B["dotnet ef migrations add Nome"]
    B --> C{Tem acesso ao banco?}
    C -- Sim --> D["dotnet ef database update"]
    C -- "Não (ex.: produção)" --> E["dotnet ef migrations script -i"]
    E --> F[DBA executa o .sql]
```

## O arquivo da migration

| Método | O que faz |
|--------|-----------|
| `Up` | As mudanças da migração. Pode receber scripts SQL extras que rodam ao **aplicar**. |
| `Down` | **Reverte** o que o `Up` fez. Pode receber scripts SQL extras que rodam ao **desfazer**. |

Arquivos gerados em `Migrations/`:
- `20240305001914_PrimeiraMigracao.cs`: tem o `Up` e o `Down`
- `...Designer.cs`: metadados da migration
- `ApplicationContextModelSnapshot.cs`: **foto do modelo atual**, usada para calcular a próxima diferença

## Script SQL: normal × idempotente

| | Comando | Exemplo no repo |
|-|---------|-----------------|
| Normal | `dotnet ef migrations script -p <CSPROJ> -o <ARQUIVO.sql>` | [`PrimeiraMigracao.sql`](../EntityFramework/Curso/CursoEFCore/PrimeiraMigracao.sql) |
| Idempotente | `... -i` | [`Idempotente.sql`](../EntityFramework/Curso/CursoEFCore/Idempotente.sql) |

Gerar o script é necessário quando **não há acesso ao banco de produção**.
O **idempotente** envolve cada migration num `IF NOT EXISTS (SELECT * FROM [curso_ef_core] WHERE [MigrationId] = ...)`. Assim, pode ser executado mais de uma vez sem erro: a validação é feita com base na migration registrada na tabela de histórico.

## Aplicar via código (só desenvolvimento)
No projeto, é a **opção 1 do menu** (`AplicarMigrations` em `Program.cs`).

```csharp
using var db = new ApplicationContext();
db.Database.Migrate();                                   // aplica as migrations pendentes
var existe = db.Database.GetPendingMigrations().Any();   // verifica se há pendentes
```

> Em produção, prefira o script ou o `database update` num pipeline. `Migrate()` no startup da aplicação pode causar problemas com várias instâncias subindo ao mesmo tempo.
