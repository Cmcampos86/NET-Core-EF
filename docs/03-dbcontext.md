# 3. DbContext

[← Índice](../README.md) · Código: [`Data/ApplicationContext.cs`](../EntityFramework/Curso/CursoEFCore/Data/ApplicationContext.cs)

## DbSet = tabela
```csharp
public DbSet<Pedido>  Pedidos  { get; set; }
public DbSet<Produto> Produtos { get; set; }
public DbSet<Cliente> Clientes { get; set; }
```
Cada `DbSet<T>` representa uma tabela no contexto. `PedidoItem` não tem `DbSet`, mas vira tabela mesmo assim porque é alcançado pelo relacionamento com `Pedido`.

## OnConfiguring: conexão e comportamento

| Configuração | O que faz |
|--------------|-----------|
| `UseSqlServer(_connectionString)` | Define a connection string, lida do `appsettings.json` (chave `ConnectionStrings:CursoEFCore`) |
| `TrustServerCertificate=True` | Foi necessário incluir. A partir do `Microsoft.Data.SqlClient` 4.0 a conexão é criptografada por padrão e exige um certificado confiável. Em banco local, isso libera o certificado autoassinado. |
| `UseLoggerFactory(_logger)` | Define qual log será usado. Aqui é o console, que mostra o SQL gerado. |
| `EnableSensitiveDataLogging()` | Mostra no log o **valor de cada parâmetro**. Use só em desenvolvimento. |
| `EnableRetryOnFailure(...)` | Se a conexão falhar, tenta de novo automaticamente |
| `MigrationsHistoryTable("curso_ef_core")` | Muda o nome da tabela de histórico de migrations (o padrão é `__EFMigrationsHistory`) |

### EnableRetryOnFailure
| Parâmetro | Valor no projeto | Significado |
|-----------|------------------|-------------|
| `maxRetryCount` | `2` | Quantidade de tentativas |
| `maxRetryDelay` | `5s` | Espera máxima entre as tentativas |
| `errorNumbersToAdd` | `null` | Códigos de erro **adicionais**. Com `null`, usa só os códigos padrão. |

## OnModelCreating: aplicar as configurações

| Forma | Código | Quando usar |
|-------|--------|-------------|
| 1. Uma por uma | `modelBuilder.ApplyConfiguration(new ClienteConfiguration());` | Poucas entidades |
| 2. **Todas do assembly** ✅ | `modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationContext).Assembly);` | Busca todas as classes que implementam `IEntityTypeConfiguration` |

## Propriedades "esquecidas"
O método `MapearPropriedadesEsquecidas` percorre todas as entidades e, para cada propriedade **`string`** que **não tem tipo de coluna nem tamanho máximo**, define `VARCHAR(100)`.
Sem isso, o EF criaria `nvarchar(max)`.

> ⚠️ Só pega propriedades cujo tipo no C# é `string`. Enums convertidos com `HasConversion<string>()` (como `Pedido.Status` e `Produto.TipoProduto`) continuam como `nvarchar(max)`. Dá para conferir no [`ApplicationContextModelSnapshot.cs`](../EntityFramework/Curso/CursoEFCore/Migrations/ApplicationContextModelSnapshot.cs).
