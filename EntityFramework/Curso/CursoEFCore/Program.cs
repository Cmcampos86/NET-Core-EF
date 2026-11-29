using CursoEFCore.Domain;
using CursoEFCore.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CursoEFCore
{
    class Program
    {
        private record Opcao(string Descricao, Action Executar);

        static void Main(string[] args)
        {
            var opcoes = new[]
            {
                new Opcao("Aplicar migrations pendentes", AplicarMigrations),
                new Opcao("Inserir dados", InserirDados),
                new Opcao("Inserir dados em massa", InserirDadosEmMassa),
                new Opcao("Consultar dados", ConsultarDados),
                new Opcao("Cadastrar pedido", CadastrarPedido),
                new Opcao("Consultar pedido (carregamento adiantado)", ConsultarPedidoCarregamentoAdiantado),
                new Opcao("Atualizar dados", AtualizarDados),
                new Opcao("Remover registro", RemoverRegistro),
            };

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Curso EF Core ===");
                for (int i = 0; i < opcoes.Length; i++)
                    Console.WriteLine($"{i + 1} - {opcoes[i].Descricao}");
                Console.WriteLine("0 - Sair");
                Console.Write("Opção: ");

                var entrada = Console.ReadLine();
                if (entrada is null || entrada == "0")
                    break;

                if (!int.TryParse(entrada, out var numero) || numero < 1 || numero > opcoes.Length)
                {
                    Console.WriteLine("Opção inválida.");
                    continue;
                }

                try
                {
                    opcoes[numero - 1].Executar();
                    Console.WriteLine("Concluído.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro: {ex.GetBaseException().Message}");
                }
            }
        }

        // Teoria: docs/05-migrations.md#aplicar-via-código-só-desenvolvimento
        private static void AplicarMigrations()
        {
            using var db = new Data.ApplicationContext();
            var pendentes = db.Database.GetPendingMigrations().ToList();
            Console.WriteLine($"Migrations pendentes: {pendentes.Count}");
            db.Database.Migrate();
        }

        // Teoria: docs/06-crud.md#inserir
        private static void InserirDados()
        {
            var produto = new Produto
            {
                Descricao = "Produto Teste",
                CodigoBarras = "1234567891231",
                Valor = 10m,
                TipoProduto = TipoProduto.MercadoriaParaRevenda,
                Ativo = true
            };

            using var db = new Data.ApplicationContext();

            //db.Produtos.Add(produto);                    // Forma 1
            //db.Set<Produto>().Add(produto);              // Forma 2
            //db.Entry(produto).State = EntityState.Added; // Forma 3
            db.Add(produto);                               // Forma 4

            var registros = db.SaveChanges();
            Console.WriteLine($"Total Registro(s): {registros}");
        }

        // Teoria: docs/06-crud.md#em-massa
        private static void InserirDadosEmMassa()
        {
            var produto = new Produto
            {
                Descricao = "Produto Teste",
                CodigoBarras = "1234567891231",
                Valor = 10m,
                TipoProduto = TipoProduto.MercadoriaParaRevenda,
                Ativo = true
            };

            var cliente = new Cliente
            {
                Nome = "Rafael Almeida",
                CEP = "99999000",
                Cidade = "Itabaiana",
                Estado = "SE",
                Telefone = "99000001111",
            };

            var listaClientes = new[]
            {
                new Cliente
                {
                    Nome = "Teste 1",
                    CEP = "99999000",
                    Cidade = "Itabaiana",
                    Estado = "SE",
                    Telefone = "99000001115",
                },
                new Cliente
                {
                    Nome = "Teste 2",
                    CEP = "99999000",
                    Cidade = "Itabaiana",
                    Estado = "SE",
                    Telefone = "99000001116",
                },
            };


            using var db = new Data.ApplicationContext();
            //db.AddRange(produto, cliente);
            db.Set<Cliente>().AddRange(listaClientes);
            //db.Clientes.AddRange(listaClientes);

            var registros = db.SaveChanges();
            Console.WriteLine($"Total Registro(s): {registros}");
        }

        // Teoria: docs/06-crud.md#consultar
        private static void ConsultarDados()
        {
            using var db = new Data.ApplicationContext();
            //var consultaPorSintaxe = (from c in db.Clientes where c.Id>0 select c).ToList();
            var consultaPorMetodo = db.Clientes
                .Where(p => p.Id > 0)
                .OrderBy(p => p.Id)
                .ToList();

            foreach (var cliente in consultaPorMetodo)
            {
                Console.WriteLine($"Consultando Cliente: {cliente.Id}");
                //db.Clientes.Find(cliente.Id);
                db.Clientes.FirstOrDefault(p => p.Id == cliente.Id);
            }
        }

        // Teoria: docs/06-crud.md#com-filhos
        private static void CadastrarPedido()
        {
            using var db = new Data.ApplicationContext();

            var cliente = db.Clientes.FirstOrDefault();
            var produto = db.Produtos.FirstOrDefault();

            var pedido = new Pedido
            {
                ClienteId = cliente.Id,
                IniciadoEm = DateTime.Now,
                FinalizadoEm = DateTime.Now,
                Observacao = "Pedido Teste",
                Status = StatusPedido.Analise,
                TipoFrete = TipoFrete.SemFrete,
                Itens = new List<PedidoItem>
                 {
                     new PedidoItem
                     {
                         ProdutoId = produto.Id,
                         Desconto = 0,
                         Quantidade = 1,
                         Valor = 10,
                     }
                 }
            };

            db.Pedidos.Add(pedido);

            db.SaveChanges();
        }

        // Teoria: docs/06-crud.md#carregamento-adiantado-eager-loading
        private static void ConsultarPedidoCarregamentoAdiantado()
        {
            using var db = new Data.ApplicationContext();
            var pedidos = db
                .Pedidos
                .Include(p => p.Itens)
                    .ThenInclude(p => p.Produto)
                .ToList();

            Console.WriteLine($"Consultando pedidos: {pedidos.Count}");
        }

        // Teoria: docs/06-crud.md#atualizar
        private static void AtualizarDados()
        {
            using var db = new Data.ApplicationContext();

            // Conectado
            //var cliente = db.Clientes.Find(1);
            //cliente.Nome = "Cliente Alterado Passo 2";
            //db.Entry(cliente).State = EntityState.Modified;

            // Desconectado
            var cliente = new Cliente
            {
                Id = 1
            };

            var clienteDesconectado = new
            {
                Nome = "Cliente Desconectado Passo 3",
                Telefone = "7966669999"
            };

            db.Attach(cliente);
            db.Entry(cliente).CurrentValues.SetValues(clienteDesconectado);

            //db.Clientes.Update(cliente); // Evitar: atualiza todas as colunas
            db.SaveChanges();
        }

        // Teoria: docs/06-crud.md#remover
        private static void RemoverRegistro()
        {
            using var db = new Data.ApplicationContext();

            //var cliente = db.Clientes.Find(2);  // Conectado
            var cliente = new Cliente { Id = 3 }; // Desconectado

            //db.Clientes.Remove(cliente);                     // Forma 1
            //db.Remove(cliente);                              // Forma 2
            db.Entry(cliente).State = EntityState.Deleted;     // Forma 3

            db.SaveChanges();
        }
    }
}
