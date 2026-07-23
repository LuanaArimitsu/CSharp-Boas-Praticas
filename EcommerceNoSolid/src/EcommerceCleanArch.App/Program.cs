using EcommerceCleanArch.Application.Interfaces;
using EcommerceCleanArch.Application.Services;
using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Factories;
using EcommerceCleanArch.Domain.Interfaces;
using EcommerceCleanArch.Domain.ValueObjects;
using EcommerceCleanArch.Infrastructure.Repositories;

namespace EcommerceCleanArch;

class Program
{
    private static RepositorioProduto _repositorioProduto = null!;
    private static RepositorioCliente _repositorioCliente = null!;
    private static RepositorioPedido _repositorioPedido = null!;
    private static SimpleNotificationService _notificationService = null!;
    private static EcommerceMegaService _megaService = null!;

    static async Task Main(string[] args)
    {
        Console.Clear();
        ExibirCabecalho();
        
        ConfigureServices();
        await SeedInitialData();
        
        await ExecutarMenuPrincipal();
        
        ExibirRodape();
    }

    private static void ExibirCabecalho()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    E-COMMERCE CLEAN ARCHITECTURE            ║");
        Console.WriteLine("║                    Demonstração Interativa                  ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
    }

    private static void ExibirRodape()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║  Obrigado por testar o E-commerce Clean Architecture!       ║");
        Console.WriteLine("║  Pressione qualquer tecla para sair...                      ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.ReadKey();
    }

    private static void ConfigureServices()
    {
        _repositorioProduto = new RepositorioProduto();
        _repositorioCliente = new RepositorioCliente();
        _repositorioPedido = new RepositorioPedido();
        _notificationService = new SimpleNotificationService("email", true);
        
        // ❌ VIOLAÇÃO DIP: Passando classes concretas ao invés de interfaces
        _megaService = new EcommerceMegaService(
            _repositorioProduto,
            _repositorioPedido, 
            _repositorioCliente,
            _notificationService);
    }

    private static async Task SeedInitialData()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("⏳ Inicializando dados do e-commerce...");
        Console.ResetColor();

        // Criar produtos iniciais
        var produtos = new[]
        {
            FabricaProduto.CriarProdutoEletronico("iPhone 14", "Smartphone Apple iPhone 14 128GB", 4999.99m, 10),
            FabricaProduto.CriarProdutoEletronico("MacBook Pro", "MacBook Pro 13\" M2 256GB", 8999.99m, 5),
            FabricaProduto.CriarProdutoEletronico("iPad Air", "iPad Air 10.9\" WiFi 64GB", 3499.99m, 8),
            FabricaProduto.CriarProdutoLivro("Clean Code", "Livro sobre código limpo por Robert Martin", 89.90m, 20),
            FabricaProduto.CriarProdutoLivro("Padrões de Projeto", "Gang of Four - Design Patterns", 129.90m, 15),
            FabricaProduto.CriarProduto("roupas", "Camiseta Tech", "Camiseta 100% algodão para desenvolvedores", 49.90m, 25)
        };

        foreach (var produto in produtos)
        {
            await _repositorioProduto.AdicionarAsync(produto);
        }

        // Criar clientes iniciais
        var clientes = new[]
        {
            FabricaCliente.CriarClientePessoaFisica("João Silva", "joao@email.com", "(11) 99999-9999", "Rua das Flores, 123"),
            FabricaCliente.CriarClientePessoaFisica("Maria Santos", "maria@email.com", "(11) 88888-8888", "Av. Paulista, 456"),
            FabricaCliente.CriarClientePessoaJuridica("Tech Corp LTDA", "contato@techcorp.com", "(11) 77777-7777", "Rua da Inovação, 789")
        };

        foreach (var cliente in clientes)
        {
            await _repositorioCliente.AdicionarAsync(cliente);
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("✅ Dados inicializados com sucesso!");
        Console.ResetColor();
        Console.WriteLine();
    }

    private static async Task ExecutarMenuPrincipal()
    {
        bool continuarExecucao = true;

        while (continuarExecucao)
        {
            ExibirMenuPrincipal();
            var opcao = Console.ReadLine();

            try
            {
                switch (opcao)
                {
                    case "1":
                        await MenuGerenciarProdutos();
                        break;
                    case "2":
                        await MenuGerenciarClientes();
                        break;
                    case "3":
                        await MenuGerenciarPedidos();
                        break;
                    case "4":
                        await MenuDemonstrarPatterns();
                        break;
                    case "5":
                        await ExibirRelatorios();
                        break;
                    case "0":
                        continuarExecucao = false;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("❌ Opção inválida! Pressione qualquer tecla...");
                        Console.ResetColor();
                        Console.ReadKey();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Erro: {ex.Message}");
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ResetColor();
                Console.ReadKey();
            }
        }
    }

    private static void ExibirMenuPrincipal()
    {
        Console.Clear();
        ExibirCabecalho();
        
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("┌─────────────────── MENU PRINCIPAL ─────────────────────┐");
        Console.WriteLine("│                                                        │");
        Console.WriteLine("│  1️⃣  Gerenciar Produtos                               │");
        Console.WriteLine("│  2️⃣  Gerenciar Clientes                               │");
        Console.WriteLine("│  3️⃣  Gerenciar Pedidos                                │");
        Console.WriteLine("│  4️⃣  Demonstrar Design Patterns                       │");
        Console.WriteLine("│  5️⃣  Exibir Relatórios                                │");
        Console.WriteLine("│  0️⃣  Sair                                             │");
        Console.WriteLine("│                                                        │");
        Console.WriteLine("└────────────────────────────────────────────────────────┘");
        Console.ResetColor();
        Console.Write("\n👉 Escolha uma opção: ");
    }

    #region Menu Produtos

    private static async Task MenuGerenciarProdutos()
    {
        bool voltarMenu = false;

        while (!voltarMenu)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("📦 GERENCIAMENTO DE PRODUTOS");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("1. Listar todos os produtos");
            Console.WriteLine("2. Buscar produto por ID");
            Console.WriteLine("3. Buscar produtos por categoria");
            Console.WriteLine("4. Criar novo produto");
            Console.WriteLine("5. Atualizar estoque");
            Console.WriteLine("0. Voltar ao menu principal");
            Console.Write("\n👉 Escolha uma opção: ");

            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    await ListarTodosProdutos();
                    break;
                case "2":
                    await BuscarProdutoPorId();
                    break;
                case "3":
                    await BuscarProdutosPorCategoria();
                    break;
                case "4":
                    await CriarNovoProduto();
                    break;
                case "5":
                    await AtualizarEstoqueProduto();
                    break;
                case "0":
                    voltarMenu = true;
                    break;
                default:
                    Console.WriteLine("❌ Opção inválida!");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private static async Task ListarTodosProdutos()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("📋 LISTA DE PRODUTOS");
        Console.ResetColor();
        Console.WriteLine();

        var produtos = await _megaService.ObterTodosProdutosAsync();
        
        if (!produtos.Any())
        {
            Console.WriteLine("Nenhum produto encontrado.");
        }
        else
        {
            Console.WriteLine($"{"ID",-38} {"Nome",-20} {"Categoria",-15} {"Preço",-12} {"Estoque",-8}");
            Console.WriteLine(new string('-', 95));
            
            foreach (var produto in produtos)
            {
                Console.WriteLine($"{produto.Id,-38} {produto.Nome,-20} {produto.Categoria,-15} {produto.Preco,-12:C} {produto.QuantidadeEstoque,-8}");
            }
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    private static async Task BuscarProdutoPorId()
    {
        Console.Clear();
        Console.WriteLine("🔍 BUSCAR PRODUTO POR ID");
        Console.WriteLine();

        Console.Write("Digite o ID do produto: ");
        var inputId = Console.ReadLine();

        if (Guid.TryParse(inputId, out var id))
        {
            var produto = await _megaService.ObterProdutoPorIdAsync(id);
            
            if (produto != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✅ Produto encontrado:");
                Console.ResetColor();
                Console.WriteLine($"ID: {produto.Id}");
                Console.WriteLine($"Nome: {produto.Nome}");
                Console.WriteLine($"Descrição: {produto.Descricao}");
                Console.WriteLine($"Categoria: {produto.Categoria}");
                Console.WriteLine($"Preço: {produto.Preco:C}");
                Console.WriteLine($"Estoque: {produto.QuantidadeEstoque}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("⚠️ Produto não encontrado.");
                Console.ResetColor();
            }
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ ID inválido!");
            Console.ResetColor();
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    private static async Task BuscarProdutosPorCategoria()
    {
        Console.Clear();
        Console.WriteLine("🏷️ BUSCAR PRODUTOS POR CATEGORIA");
        Console.WriteLine();

        Console.WriteLine("Categorias disponíveis: Eletrônicos, Livros, Roupas");
        Console.Write("Digite a categoria: ");
        var categoria = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(categoria))
        {
            var produtos = await _megaService.ObterProdutosPorCategoriaAsync(categoria);
            
            Console.WriteLine($"\n📦 Produtos da categoria '{categoria}':");
            Console.WriteLine();

            if (!produtos.Any())
            {
                Console.WriteLine("Nenhum produto encontrado nesta categoria.");
            }
            else
            {
                foreach (var produto in produtos)
                {
                    Console.WriteLine($"• {produto.Nome} - {produto.Preco:C} (Estoque: {produto.QuantidadeEstoque})");
                }
            }
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    private static async Task CriarNovoProduto()
    {
        Console.Clear();
        Console.WriteLine("➕ CRIAR NOVO PRODUTO");
        Console.WriteLine();

        try
        {
            Console.Write("Nome do produto: ");
            var nome = Console.ReadLine();

            Console.Write("Descrição: ");
            var descricao = Console.ReadLine();

            Console.WriteLine("Categorias: 1-Eletrônicos, 2-Livros, 3-Roupas");
            Console.Write("Escolha a categoria (1-3): ");
            var categoriaOpcao = Console.ReadLine();

            Console.Write("Preço: R$ ");
            var precoInput = Console.ReadLine();

            Console.Write("Quantidade em estoque: ");
            var estoqueInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(descricao))
            {
                Console.WriteLine("❌ Nome e descrição são obrigatórios!");
                Console.ReadKey();
                return;
            }

            if (!decimal.TryParse(precoInput, out var preco) || preco <= 0)
            {
                Console.WriteLine("❌ Preço inválido!");
                Console.ReadKey();
                return;
            }

            if (!int.TryParse(estoqueInput, out var estoque) || estoque < 0)
            {
                Console.WriteLine("❌ Estoque inválido!");
                Console.ReadKey();
                return;
            }

            Produto produto = categoriaOpcao switch
            {
                "1" => FabricaProduto.CriarProdutoEletronico(nome, descricao, preco, estoque),
                "2" => FabricaProduto.CriarProdutoLivro(nome, descricao, preco, estoque),
                "3" => FabricaProduto.CriarProduto("roupas", nome, descricao, preco, estoque),
                _ => throw new ArgumentException("Categoria inválida!")
            };

            await _repositorioProduto.AdicionarAsync(produto);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✅ Produto '{nome}' criado com sucesso!");
            Console.WriteLine($"ID: {produto.Id}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ Erro ao criar produto: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    private static async Task AtualizarEstoqueProduto()
    {
        Console.Clear();
        Console.WriteLine("📊 ATUALIZAR ESTOQUE");
        Console.WriteLine();

        Console.Write("Digite o ID do produto: ");
        var inputId = Console.ReadLine();

        if (Guid.TryParse(inputId, out var id))
        {
            var produto = await _megaService.ObterProdutoPorIdAsync(id);
            
            if (produto != null)
            {
                Console.WriteLine($"Produto: {produto.Nome}");
                Console.WriteLine($"Estoque atual: {produto.QuantidadeEstoque}");
                Console.Write("Nova quantidade: ");
                var novaQuantidadeInput = Console.ReadLine();

                if (int.TryParse(novaQuantidadeInput, out var novaQuantidade) && novaQuantidade >= 0)
                {
                    produto.AtualizarEstoque(novaQuantidade);
                    await _repositorioProduto.AtualizarAsync(produto);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("✅ Estoque atualizado com sucesso!");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("❌ Quantidade inválida!");
                }
            }
            else
            {
                Console.WriteLine("⚠️ Produto não encontrado.");
            }
        }
        else
        {
            Console.WriteLine("❌ ID inválido!");
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    #endregion

    #region Menu Clientes

    private static async Task MenuGerenciarClientes()
    {
        bool voltarMenu = false;

        while (!voltarMenu)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("👥 GERENCIAMENTO DE CLIENTES");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("1. Listar todos os clientes");
            Console.WriteLine("2. Buscar cliente por ID");
            Console.WriteLine("3. Criar novo cliente");
            Console.WriteLine("0. Voltar ao menu principal");
            Console.Write("\n👉 Escolha uma opção: ");

            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    await ListarTodosClientes();
                    break;
                case "2":
                    await BuscarClientePorId();
                    break;
                case "3":
                    await CriarNovoCliente();
                    break;
                case "0":
                    voltarMenu = true;
                    break;
                default:
                    Console.WriteLine("❌ Opção inválida!");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private static async Task ListarTodosClientes()
    {
        Console.Clear();
        Console.WriteLine("👥 LISTA DE CLIENTES");
        Console.WriteLine();

        var clientes = await _repositorioCliente.ObterTodosAsync();
        
        if (!clientes.Any())
        {
            Console.WriteLine("Nenhum cliente encontrado.");
        }
        else
        {
            Console.WriteLine($"{"ID",-38} {"Nome",-25} {"Email",-30} {"Telefone",-15}");
            Console.WriteLine(new string('-', 110));
            
            foreach (var cliente in clientes)
            {
                Console.WriteLine($"{cliente.Id,-38} {cliente.Nome,-25} {cliente.Email.Valor,-30} {cliente.Telefone,-15}");
            }
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    private static async Task BuscarClientePorId()
    {
        Console.Clear();
        Console.WriteLine("🔍 BUSCAR CLIENTE POR ID");
        Console.WriteLine();

        Console.Write("Digite o ID do cliente: ");
        var inputId = Console.ReadLine();

        if (Guid.TryParse(inputId, out var id))
        {
            var cliente = await _repositorioCliente.ObterPorIdAsync(id);
            
            if (cliente != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✅ Cliente encontrado:");
                Console.ResetColor();
                Console.WriteLine($"ID: {cliente.Id}");
                Console.WriteLine($"Nome: {cliente.Nome}");
                Console.WriteLine($"Email: {cliente.Email.Valor}");
                Console.WriteLine($"Telefone: {cliente.Telefone}");
                Console.WriteLine($"Endereço: {cliente.Endereco}");
            }
            else
            {
                Console.WriteLine("⚠️ Cliente não encontrado.");
            }
        }
        else
        {
            Console.WriteLine("❌ ID inválido!");
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    private static async Task CriarNovoCliente()
    {
        Console.Clear();
        Console.WriteLine("➕ CRIAR NOVO CLIENTE");
        Console.WriteLine();

        try
        {
            Console.WriteLine("Tipo de cliente: 1-Pessoa Física, 2-Pessoa Jurídica");
            Console.Write("Escolha o tipo (1-2): ");
            var tipoOpcao = Console.ReadLine();

            Console.Write("Nome: ");
            var nome = Console.ReadLine();

            Console.Write("Email: ");
            var email = Console.ReadLine();

            Console.Write("Telefone: ");
            var telefone = Console.ReadLine();

            Console.Write("Endereço: ");
            var endereco = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(email) || 
                string.IsNullOrWhiteSpace(telefone) || string.IsNullOrWhiteSpace(endereco))
            {
                Console.WriteLine("❌ Todos os campos são obrigatórios!");
                Console.ReadKey();
                return;
            }

            Cliente cliente = tipoOpcao switch
            {
                "1" => FabricaCliente.CriarClientePessoaFisica(nome, email, telefone, endereco),
                "2" => FabricaCliente.CriarClientePessoaJuridica(nome, email, telefone, endereco),
                _ => throw new ArgumentException("Tipo de cliente inválido!")
            };

            await _repositorioCliente.AdicionarAsync(cliente);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✅ Cliente '{nome}' criado com sucesso!");
            Console.WriteLine($"ID: {cliente.Id}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ Erro ao criar cliente: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    #endregion

    #region Menu Pedidos

    private static async Task MenuGerenciarPedidos()
    {
        bool voltarMenu = false;

        while (!voltarMenu)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("🛒 GERENCIAMENTO DE PEDIDOS");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("1. Listar todos os pedidos");
            Console.WriteLine("2. Buscar pedido por ID");
            Console.WriteLine("3. Criar novo pedido");
            Console.WriteLine("4. Adicionar item ao pedido");
            Console.WriteLine("5. Confirmar pedido");
            Console.WriteLine("0. Voltar ao menu principal");
            Console.Write("\n👉 Escolha uma opção: ");

            var opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    await ListarTodosPedidos();
                    break;
                case "2":
                    await BuscarPedidoPorId();
                    break;
                case "3":
                    await CriarNovoPedido();
                    break;
                case "4":
                    await AdicionarItemAoPedido();
                    break;
                case "5":
                    await ConfirmarPedido();
                    break;
                case "0":
                    voltarMenu = true;
                    break;
                default:
                    Console.WriteLine("❌ Opção inválida!");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private static async Task ListarTodosPedidos()
    {
        Console.Clear();
        Console.WriteLine("📋 LISTA DE PEDIDOS");
        Console.WriteLine();

        var pedidos = await _repositorioPedido.ObterTodosAsync();
        
        if (!pedidos.Any())
        {
            Console.WriteLine("Nenhum pedido encontrado.");
        }
        else
        {
            Console.WriteLine($"{"ID",-38} {"Cliente ID",-38} {"Status",-12} {"Total",-12} {"Itens",-6}");
            Console.WriteLine(new string('-', 108));
            
            foreach (var pedido in pedidos)
            {
                Console.WriteLine($"{pedido.Id,-38} {pedido.ClienteId,-38} {pedido.Status,-12} {pedido.ValorTotal,-12:C} {pedido.Itens.Count,-6}");
            }
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    private static async Task BuscarPedidoPorId()
    {
        Console.Clear();
        Console.WriteLine("🔍 BUSCAR PEDIDO POR ID");
        Console.WriteLine();

        Console.Write("Digite o ID do pedido: ");
        var inputId = Console.ReadLine();

        if (Guid.TryParse(inputId, out var id))
        {
            var pedido = await _megaService.ObterPedidoPorIdAsync(id);
            
            if (pedido != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✅ Pedido encontrado:");
                Console.ResetColor();
                Console.WriteLine($"ID: {pedido.Id}");
                Console.WriteLine($"Cliente ID: {pedido.ClienteId}");
                Console.WriteLine($"Status: {pedido.Status}");
                Console.WriteLine($"Data de Criação: {pedido.CriadoEm:dd/MM/yyyy HH:mm}");
                Console.WriteLine($"Valor Total: {pedido.ValorTotal:C}");
                Console.WriteLine($"\nItens ({pedido.Itens.Count}):");
                
                foreach (var item in pedido.Itens)
                {
                    Console.WriteLine($"  • Produto ID: {item.ProdutoId}");
                    Console.WriteLine($"    Quantidade: {item.Quantidade}");
                    Console.WriteLine($"    Preço Unitário: {item.PrecoUnitario:C}");
                    Console.WriteLine($"    Subtotal: {item.PrecoTotal:C}");
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("⚠️ Pedido não encontrado.");
            }
        }
        else
        {
            Console.WriteLine("❌ ID inválido!");
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    private static async Task CriarNovoPedido()
    {
        Console.Clear();
        Console.WriteLine("➕ CRIAR NOVO PEDIDO");
        Console.WriteLine();

        try
        {
            Console.WriteLine("Clientes disponíveis:");
            var clientes = await _repositorioCliente.ObterTodosAsync();
            
            if (!clientes.Any())
            {
                Console.WriteLine("❌ Nenhum cliente cadastrado!");
                Console.ReadKey();
                return;
            }

            foreach (var cliente in clientes)
            {
                Console.WriteLine($"• {cliente.Id}: {cliente.Nome} ({cliente.Email.Valor})");
            }

            Console.Write("\nDigite o ID do cliente: ");
            var inputClienteId = Console.ReadLine();

            if (Guid.TryParse(inputClienteId, out var clienteId))
            {
                var cliente = await _repositorioCliente.ObterPorIdAsync(clienteId);
                
                if (cliente != null)
                {
                    var pedido = await _megaService.CriarPedidoAsync(clienteId);

                    // ❌ Observer pattern removido - MegaService já inclui notificações

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n✅ Pedido criado com sucesso!");
                    Console.WriteLine($"ID: {pedido.Id}");
                    Console.WriteLine($"Cliente: {cliente.Nome}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("⚠️ Cliente não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("❌ ID de cliente inválido!");
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ Erro ao criar pedido: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    private static async Task AdicionarItemAoPedido()
    {
        Console.Clear();
        Console.WriteLine("➕ ADICIONAR ITEM AO PEDIDO");
        Console.WriteLine();

        try
        {
            Console.Write("Digite o ID do pedido: ");
            var inputPedidoId = Console.ReadLine();

            if (!Guid.TryParse(inputPedidoId, out var pedidoId))
            {
                Console.WriteLine("❌ ID de pedido inválido!");
                Console.ReadKey();
                return;
            }

            var pedido = await _megaService.ObterPedidoPorIdAsync(pedidoId);
            if (pedido == null)
            {
                Console.WriteLine("⚠️ Pedido não encontrado.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"Pedido: {pedido.Id} (Status: {pedido.Status})");
            Console.WriteLine("\nProdutos disponíveis:");
            
            var produtos = await _megaService.ObterTodosProdutosAsync();
            foreach (var produto in produtos.Where(p => p.QuantidadeEstoque > 0))
            {
                Console.WriteLine($"• {produto.Id}: {produto.Nome} - {produto.Preco:C} (Estoque: {produto.QuantidadeEstoque})");
            }

            Console.Write("\nDigite o ID do produto: ");
            var inputProdutoId = Console.ReadLine();

            if (!Guid.TryParse(inputProdutoId, out var produtoId))
            {
                Console.WriteLine("❌ ID de produto inválido!");
                Console.ReadKey();
                return;
            }

            Console.Write("Digite a quantidade: ");
            var inputQuantidade = Console.ReadLine();

            if (!int.TryParse(inputQuantidade, out var quantidade) || quantidade <= 0)
            {
                Console.WriteLine("❌ Quantidade inválida!");
                Console.ReadKey();
                return;
            }

            await _megaService.AdicionarItemAoPedidoAsync(pedidoId, produtoId, quantidade);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✅ Item adicionado ao pedido com sucesso!");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ Erro ao adicionar item: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    private static async Task ConfirmarPedido()
    {
        Console.Clear();
        Console.WriteLine("✅ CONFIRMAR PEDIDO");
        Console.WriteLine();

        try
        {
            Console.Write("Digite o ID do pedido: ");
            var inputPedidoId = Console.ReadLine();

            if (Guid.TryParse(inputPedidoId, out var pedidoId))
            {
                var pedido = await _megaService.ObterPedidoPorIdAsync(pedidoId);
                
                if (pedido != null)
                {
                    Console.WriteLine($"Pedido: {pedido.Id}");
                    Console.WriteLine($"Status atual: {pedido.Status}");
                    Console.WriteLine($"Total: {pedido.ValorTotal:C}");
                    Console.WriteLine($"Itens: {pedido.Itens.Count}");

                    Console.Write("\nConfirmar este pedido? (s/n): ");
                    var confirmacao = Console.ReadLine();

                    if (confirmacao?.ToLower() == "s")
                    {
                        await _megaService.ConfirmarPedidoAsync(pedidoId);

                        // ❌ Observer pattern removido - MegaService já inclui notificações

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("✅ Pedido confirmado com sucesso!");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine("Operação cancelada.");
                    }
                }
                else
                {
                    Console.WriteLine("⚠️ Pedido não encontrado.");
                }
            }
            else
            {
                Console.WriteLine("❌ ID de pedido inválido!");
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"❌ Erro ao confirmar pedido: {ex.Message}");
            Console.ResetColor();
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    #endregion

    #region Design Patterns

    private static async Task MenuDemonstrarPatterns()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("🎨 DEMONSTRAÇÃO DE DESIGN PATTERNS");
        Console.ResetColor();
        Console.WriteLine();

        Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n🏭 FACTORY PATTERN:");
        Console.ResetColor();
        
        // Demonstrar Padrão Factory
        var produtoEletronico = FabricaProduto.CriarProdutoEletronico("Nintendo Switch", "Console portátil de games", 1999.99m, 3);
        var produtoLivro = FabricaProduto.CriarProdutoLivro("Design Patterns", "Livro sobre padrões de projeto", 149.90m, 12);
        var produtoRoupa = FabricaProduto.CriarProduto("roupas", "Moletom Dev", "Moletom para programadores", 89.90m, 8);

        Console.WriteLine($"✅ Produto Eletrônico criado: {produtoEletronico.Nome} - {produtoEletronico.Categoria}");
        Console.WriteLine($"✅ Produto Livro criado: {produtoLivro.Nome} - {produtoLivro.Categoria}");
        Console.WriteLine($"✅ Produto Roupa criado: {produtoRoupa.Nome} - {produtoRoupa.Categoria}");

        var clientePF = FabricaCliente.CriarClientePessoaFisica("Ana Costa", "ana@exemplo.com", "(11) 91234-5678", "Rua Nova, 456");
        var clientePJ = FabricaCliente.CriarClientePessoaJuridica("DevCorp Soluções", "contato@devcorp.com", "(11) 98765-4321", "Av. Tecnologia, 789");
        
        Console.WriteLine($"✅ Cliente PF criado: {clientePF.Nome}");
        Console.WriteLine($"✅ Cliente PJ criado: {clientePJ.Nome}");

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n📡 STRATEGY PATTERN:");
        Console.ResetColor();
        
        // Demonstrar Padrão Strategy com ServicoNotificacaoStrategy
        var servicoStrategy = new ServicoNotificacaoStrategy();
        
        Console.WriteLine("✅ Estratégias disponíveis: " + string.Join(", ", servicoStrategy.ObterEstrategiasDisponiveis()));
        Console.WriteLine("\nDemonstrando diferentes estratégias de notificação:");
        
        await servicoStrategy.EnviarNotificacaoAsync("email", "cliente@email.com", "Bem-vindo ao nosso e-commerce!");
        await servicoStrategy.EnviarNotificacaoAsync("sms", "+5511999999999", "Seu pedido foi processado!");
        await servicoStrategy.EnviarNotificacaoAsync("whatsapp", "+5511999999999", "Oferta especial para você!");
        await servicoStrategy.EnviarNotificacaoAsync("push", "device_token_123", "Nova promoção disponível!");
        
        Console.WriteLine("\n🎯 Demonstrando envio múltiplo:");
        await servicoStrategy.EnviarMultiplasNotificacoesAsync("cliente@teste.com", "Pedido confirmado!", "email", "sms", "push");

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n👁️ OBSERVER PATTERN:");
        Console.ResetColor();
        
        // Demonstrar Padrão Observer com ServicoPedido
        Console.WriteLine("✅ Criando serviço de pedidos com observers...");
        
        var servicoPedido = new ServicoPedido(_repositorioPedido);
        var observadorNotificacao = new ObservadorNotificacaoPedido(_notificationService);
        var observadorAuditoria = new ObservadorAuditoriaPedido();
        
        // Registrar observers
        servicoPedido.AdicionarObservador(observadorNotificacao);
        servicoPedido.AdicionarObservador(observadorAuditoria);
        
        Console.WriteLine("📝 Criando pedido com padrão Observer...");
        await _repositorioCliente.AdicionarAsync(clientePF);
        await _repositorioProduto.AdicionarAsync(produtoEletronico);
        var pedidoObserver = await servicoPedido.CriarPedidoAsync(clientePF.Id);
        
        Console.WriteLine("\n📦 Adicionando item ao pedido...");
        var pedidoCompleto = await _repositorioPedido.ObterPorIdAsync(pedidoObserver.Id);
        pedidoCompleto?.AdicionarItem(produtoEletronico, 1);
        if (pedidoCompleto != null)
            await _repositorioPedido.AtualizarAsync(pedidoCompleto);
        
        Console.WriteLine("\n📋 Confirmando pedido (irá notificar todos os observers)...");
        await servicoPedido.ConfirmarPedidoAsync(pedidoObserver.Id);
        
        Console.WriteLine("\n🏁 Concluindo pedido (irá notificar todos os observers)...");
        await servicoPedido.ConcluirPedidoAsync(pedidoObserver.Id);

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n🗄️ REPOSITORY PATTERN:");
        Console.ResetColor();
        
        Console.WriteLine("✅ Padrão Repository implementado para todas as entidades:");
        Console.WriteLine("   • IRepositorioProduto -> RepositorioProduto");
        Console.WriteLine("   • IRepositorioCliente -> RepositorioCliente");
        Console.WriteLine("   • IRepositorioPedido -> RepositorioPedido");
        Console.WriteLine("   • Abstração de acesso a dados com interfaces bem definidas");

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n💉 DEPENDENCY INJECTION:");
        Console.ResetColor();
        
        Console.WriteLine("✅ Injeção de dependência implementada nos serviços:");
        Console.WriteLine("   • ServicoPedido recebe IRepositorioPedido via constructor");
        Console.WriteLine("   • ObservadorNotificacaoPedido recebe IServicoNotificacao");
        Console.WriteLine("   • ServicoNotificacaoStrategy usa diferentes estratégias dinamicamente");
        Console.WriteLine("   • EcommerceMegaService recebe todas as dependências concretas (❌ VIOLA DIP)");

        Console.WriteLine("\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n✨ Design Patterns implementados com sucesso:");
        Console.WriteLine("   🏭 Factory Method - Criação de produtos e clientes");
        Console.WriteLine("   👁️ Observer - Notificações automáticas de mudanças de estado");
        Console.WriteLine("   📡 Strategy - Algoritmos intercambiáveis de notificação"); 
        Console.WriteLine("   🗄️ Repository - Abstração de acesso a dados");
        Console.WriteLine("   💉 Dependency Injection - Inversão de controle");
        Console.ResetColor();
        
        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    #endregion

    #region Relatórios

    private static async Task ExibirRelatorios()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("📊 RELATÓRIOS DO SISTEMA");
        Console.ResetColor();
        Console.WriteLine();

        var produtos = await _megaService.ObterTodosProdutosAsync();
        var clientes = await _repositorioCliente.ObterTodosAsync();
        var pedidos = await _repositorioPedido.ObterTodosAsync();

        Console.WriteLine("┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                     RESUMO GERAL                           │");
        Console.WriteLine("├─────────────────────────────────────────────────────────────┤");
        Console.WriteLine($"│  📦 Total de Produtos: {produtos.Count(),-35} │");
        Console.WriteLine($"│  👥 Total de Clientes: {clientes.Count(),-35} │");
        Console.WriteLine($"│  🛒 Total de Pedidos: {pedidos.Count(),-36} │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

        Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                   PRODUTOS POR CATEGORIA                   │");
        Console.WriteLine("├─────────────────────────────────────────────────────────────┤");
        
        var produtosPorCategoria = produtos.GroupBy(p => p.Categoria);
        foreach (var grupo in produtosPorCategoria)
        {
            Console.WriteLine($"│  {grupo.Key}: {grupo.Count()} produtos{new string(' ', Math.Max(0, 37 - grupo.Key.Length - grupo.Count().ToString().Length))} │");
        }
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

        Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                    PEDIDOS POR STATUS                      │");
        Console.WriteLine("├─────────────────────────────────────────────────────────────┤");
        
        var pedidosPorStatus = pedidos.GroupBy(p => p.Status.ToString());
        foreach (var grupo in pedidosPorStatus)
        {
            Console.WriteLine($"│  {grupo.Key}: {grupo.Count()} pedidos{new string(' ', Math.Max(0, 38 - grupo.Key.Length - grupo.Count().ToString().Length))} │");
        }
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

        Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
        Console.WriteLine("│                      VALORES FINANCEIROS                   │");
        Console.WriteLine("├─────────────────────────────────────────────────────────────┤");
        
        var valorTotalPedidos = pedidos.Sum(p => p.ValorTotal.Quantia);
        var valorMedioPedido = pedidos.Any() ? pedidos.Average(p => p.ValorTotal.Quantia) : 0;
        var valorEstoque = produtos.Sum(p => p.Preco.Quantia * p.QuantidadeEstoque);

        Console.WriteLine($"│  💰 Valor Total dos Pedidos: {valorTotalPedidos:C,-25} │");
        Console.WriteLine($"│  📊 Valor Médio por Pedido: {valorMedioPedido:C,-26} │");
        Console.WriteLine($"│  📦 Valor Total em Estoque: {valorEstoque:C,-26} │");
        Console.WriteLine("└─────────────────────────────────────────────────────────────┘");

        if (produtos.Any())
        {
            Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│                     TOP 5 PRODUTOS                         │");
            Console.WriteLine("├─────────────────────────────────────────────────────────────┤");
            
            var topProdutos = produtos.OrderByDescending(p => p.Preco.Quantia).Take(5);
            foreach (var produto in topProdutos)
            {
                var nomeTruncado = produto.Nome.Length > 25 ? produto.Nome[..22] + "..." : produto.Nome;
                Console.WriteLine($"│  {nomeTruncado,-25} {produto.Preco,-15:C}  │");
            }
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
    }

    #endregion
}