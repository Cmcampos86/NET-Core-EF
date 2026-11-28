# 1. Conceitos

[← Índice](../README.md)

## ORM
**Object Relational Mapping**: mapeia as **classes** do projeto para as **tabelas** do banco de dados. Você trabalha com objetos, e o EF gera o SQL.

> As queries SQL geradas pelo **EF Core** são mais otimizadas que as do **EF 6** (o Entity Framework clássico).

## Composição de classes
É quando uma classe depende de outra, gerando um **relacionamento**. Por exemplo, `Pedido` tem um `Cliente` e uma lista de `PedidoItem`.

## Code First × Database First

| Abordagem | Como funciona |
|-----------|---------------|
| **Code First** | Você cria as **classes**, e o banco é gerado a partir delas (via migrations). **É o que este projeto usa.** |
| **Database First** | O **banco** já existe. Há duas alternativas:<br>1. Escrever as classes manualmente de acordo com o banco.<br>2. Fazer engenharia reversa do banco, sem escrever as classes à mão. Esse processo se chama **Scaffold**. |

## DbContext
É a combinação dos padrões **Unit of Work** e **Repository**. Contém o conjunto de métodos que gravam e leem informações do banco.
Neste projeto é o [`ApplicationContext`](03-dbcontext.md).

## Migrations
**Versionam o modelo de dados** de acordo com as últimas alterações nas classes. Detalhes em [Migrations](05-migrations.md).
