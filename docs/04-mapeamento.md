# 4. Mapeamento

[← Índice](../README.md) · Código: [`Domain/`](../EntityFramework/Curso/CursoEFCore/Domain) e [`Data/Configurations/`](../EntityFramework/Curso/CursoEFCore/Data/Configurations)

## Modelo do banco

```mermaid
erDiagram
    Clientes ||--o{ Pedidos : "faz"
    Pedidos ||--|{ PedidoItens : "tem (cascade)"
    Produtos ||--o{ PedidoItens : "aparece em"

    Clientes {
        int Id PK
        VARCHAR80 Nome
        CHAR11 Phone "índice idx_cliente_telefone"
        CHAR8 CEP
        CHAR2 Estado
        nvarchar60 Cidade
    }
    Pedidos {
        int Id PK
        int ClienteId FK
        datetime2 IniciadoEm "default GETDATE()"
        datetime2 FinalizadoEm
        int TipoFrete "enum como int"
        nvarchar Status "enum como texto"
        VARCHAR512 Observacao
    }
    PedidoItens {
        int Id PK
        int PedidoId FK
        int ProdutoId FK
        int Quantidade "default 0"
        decimal Valor "default 0"
        decimal Desconto "default 0"
    }
    Produtos {
        int Id PK
        VARCHAR14 CodigoBarras
        VARCHAR60 Descricao
        decimal Valor
        nvarchar TipoProduto "enum como texto"
        bit Ativo
    }
```

## Data Annotations × Fluent API

As duas formas configuram o mesmo modelo. O `Cliente` usa as duas ao mesmo tempo, então serve de comparação:

| Configuração | Data Annotation (na entidade) | Fluent API (no `IEntityTypeConfiguration`) |
|--------------|-------------------------------|--------------------------------------------|
| Nome da tabela | `[Table("Clientes")]` | `builder.ToTable("Clientes")` |
| Chave primária | `[Key]` | `builder.HasKey(p => p.Id)` |
| Obrigatório | `[Required]` | `.IsRequired()` |
| Nome da coluna | `[Column("Phone")]` | `.HasColumnName("Phone")` |
| Tamanho | `[MaxLength(60)]` | `.HasMaxLength(60)` |

> Se as duas formas configurarem a mesma coisa de jeitos diferentes, **a Fluent API vence**.
> Fluent API é o mais usado em projetos reais porque deixa a entidade limpa, sem dependência do EF.

## Fluent API: cola

| Objetivo | Código | Exemplo no projeto |
|----------|--------|--------------------|
| Tipo exato da coluna | `.HasColumnType("VARCHAR(80)")` | `Cliente.Nome` |
| Tamanho (deixa o EF escolher o tipo) | `.HasMaxLength(60)` | `Cliente.Cidade` → `nvarchar(60)` |
| Enum gravado como **texto** | `.HasConversion<string>()` | `Pedido.Status`, `Produto.TipoProduto` |
| Enum gravado como **número** | `.HasConversion<int>()` | `Pedido.TipoFrete` |
| Valor padrão fixo | `.HasDefaultValue(0)` | `PedidoItem.Quantidade` |
| Valor padrão via SQL | `.HasDefaultValueSql("GETDATE()").ValueGeneratedOnAdd()` | `Pedido.IniciadoEm` |
| Índice | `builder.HasIndex(i => i.Telefone).HasName("idx_...")` | `Cliente.Telefone` |

> ⚠️ `HasName` em índice está **obsoleto** desde o EF Core 5. O nome atual é `HasDatabaseName("idx_cliente_telefone")`. Funciona, mas gera um warning.

## Relacionamento 1:N com cascade

```csharp
builder.HasMany(p => p.Itens)          // um Pedido tem muitos Itens
       .WithOne(p => p.Pedido)         // cada Item pertence a um Pedido
       .OnDelete(DeleteBehavior.Cascade); // apagar o Pedido apaga os Itens
```

As FKs `ClienteId` e `ProdutoId` são criadas por **convenção**: propriedade `<Entidade>Id` + propriedade de navegação.

## Por que quase tudo virou NOT NULL?
O `.csproj` tem `<Nullable>enable</Nullable>`. Com isso, o EF trata `string` (não anulável) como **obrigatório**.
Por isso `Telefone` e `Observacao` saíram `NOT NULL` mesmo sem `IsRequired()`. Para permitir nulo, use `string?`.
