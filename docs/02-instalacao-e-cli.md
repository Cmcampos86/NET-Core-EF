# 2. Instalação e CLI

[← Índice](../README.md)

## Pacotes NuGet

| Pacote | Para quê |
|--------|----------|
| `Microsoft.EntityFrameworkCore.SqlServer` | Provider do SQL Server (o EF em si) |
| `Microsoft.EntityFrameworkCore.Design` | **Gera** as migrations |
| `Microsoft.EntityFrameworkCore.Tools` | Disponibiliza os **comandos** de migration (Package Manager Console) |
| `Microsoft.Extensions.Logging.Console` | Log do SQL gerado no console (usado no [DbContext](03-dbcontext.md)) |

## CLI do EF (instalar uma vez)

```bash
dotnet tool install --global dotnet-ef --version <NUMERO_VERSAO>
dotnet ef            # mostra a versão instalada
```

## Cola de comandos

### Projeto e solution
| Ação | Comando |
|------|---------|
| Criar solution | `dotnet new sln -n <NOME_PROJETO>` |
| Criar console | `dotnet new console -n <NOME_PROJETO> -o Curso -f net8.0` |
| Adicionar projeto à solution | `dotnet sln <NOME_SOLUTION.sln> add <CAMINHO_CSPROJ>` |

> No `dotnet new console`: `-o` é a pasta de saída e `-f` é o framework. O curso usava `netcoreapp3.1`, mas este projeto está em `net8.0`.

### Migrations
| Ação | Comando |
|------|---------|
| Criar migration | `dotnet ef migrations add <NOME> -p <CSPROJ> -o <PASTA_MIGRATIONS> -c <CONTEXTO>` |
| Aplicar no banco | `dotnet ef database update -p <CSPROJ> -v` |
| Gerar script SQL | `dotnet ef migrations script -p <CSPROJ> -o <ARQUIVO.sql>` |
| Gerar script **idempotente** | `dotnet ef migrations script -p <CSPROJ> -o <ARQUIVO.sql> -i` |
| Remover última migration | `dotnet ef migrations remove -p <CSPROJ>` |

Significado das flags: `-p` = projeto (.csproj) · `-o` = saída · `-c` = DbContext · `-v` = verbose · `-i` = idempotente.
