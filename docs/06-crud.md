# 6. CRUD

[← Índice](../README.md) · Código: [`Program.cs`](../EntityFramework/Curso/CursoEFCore/Program.cs). Rode o projeto e escolha o exemplo no menu.

Nada vai para o banco até chamar **`db.SaveChanges()`**, que retorna a quantidade de registros afetados.

## Inserir
Método: `InserirDados()`

| Forma | Código | Recomendado |
|-------|--------|:-----------:|
| 1 | `db.Produtos.Add(produto);` | ✅ |
| 2 | `db.Set<Produto>().Add(produto);` | ✅ |
| 3 | `db.Entry(produto).State = EntityState.Added;` | |
| 4 | `db.Add(produto);` | |

> Mesmo chamando as 4 formas com o mesmo objeto, o EF **rastreia a instância** e insere **um** registro só, não quatro.

### Em massa
Método: `InserirDadosEmMassa()`

| Código | Uso |
|--------|-----|
| `db.AddRange(produto, cliente);` | Instâncias de tipos diferentes, uma de cada |
| `db.Set<Cliente>().AddRange(lista);` | Uma lista do mesmo tipo |
| `db.Clientes.AddRange(lista);` | Igual ao anterior |

### Com filhos
Método: `CadastrarPedido()`. Ao adicionar um `Pedido` com a lista `Itens` preenchida, o EF insere o pedido **e** os itens no mesmo `SaveChanges`.

## Consultar
Método: `ConsultarDados()`

| Sintaxe | Código |
|---------|--------|
| Por sintaxe de consulta (LINQ query) | `(from c in db.Clientes where c.Id > 0 select c).ToList()` |
| **Por método** ✅ | `db.Clientes.Where(p => p.Id > 0).OrderBy(p => p.Id).ToList()` |

### Find × FirstOrDefault
| | `Find(id)` | `FirstOrDefault(p => ...)` |
|-|------------|----------------------------|
| Busca por | Só pela **chave primária** | Qualquer condição |
| Vai ao banco? | Primeiro procura nas entidades **já carregadas em memória** (rastreadas). Só vai ao banco se não achar. | **Sempre** consulta o banco |

### Carregamento adiantado (Eager Loading)
Método: `ConsultarPedidoCarregamentoAdiantado()`
```csharp
db.Pedidos
  .Include(p => p.Itens)            // carrega a lista de itens
      .ThenInclude(p => p.Produto)  // e o Produto de cada item
  .ToList();
```
Sem o `Include`, `pedido.Itens` viria **nulo**: o EF não carrega relacionamentos automaticamente.

## Atualizar
Método: `AtualizarDados()`

| Forma | Como | O que o UPDATE altera |
|-------|------|-----------------------|
| **Conectada** | `Find(1)` → altera a propriedade → `SaveChanges()` | Só as colunas alteradas |
| `Update()` | `db.Clientes.Update(cliente)` | ⚠️ **Todas** as colunas, mesmo as que não mudaram. Evite. |
| **Desconectada** ✅ | `Attach` + `SetValues` (abaixo) | Só as colunas alteradas, **sem SELECT antes** |

```csharp
var cliente = new Cliente { Id = 1 };                 // não consulta o banco
var dados   = new { Nome = "Novo nome", Telefone = "7966669999" };

db.Attach(cliente);                                    // passa a rastrear
db.Entry(cliente).CurrentValues.SetValues(dados);      // marca só o que mudou
db.SaveChanges();
```

## Remover
Método: `RemoverRegistro()`

| Forma | Código |
|-------|--------|
| 1 | `db.Clientes.Remove(cliente);` |
| 2 | `db.Remove(cliente);` |
| 3 | `db.Entry(cliente).State = EntityState.Deleted;` |

Para obter o `cliente`:
- **Conectado**: `db.Clientes.Find(2)` faz um SELECT antes.
- **Desconectado**: `new Cliente { Id = 3 }` não faz SELECT, só o DELETE.
