using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.ValueObjects;
using EcommerceCleanArch.Infrastructure.Repositories;

namespace EcommerceCleanArch.Application.Services;

// Service that violates Dependency Inversion Principle
// This service depends directly on concrete implementations instead of abstractions
public class TightlyCoupledService
{
    // Direct dependencies on concrete classes - violates DIP
    private readonly RepositorioProduto _produtoRepo;
    private readonly RepositorioPedido _pedidoRepo;
    private readonly RepositorioCliente _clienteRepo;
    private readonly HardcodedNotificationService _emailNotification;
    private readonly HardcodedNotificationService _smsNotification;
    private readonly DirectInstantiationService _instantiationService;
    
    // Constructor that forces concrete dependencies
    public TightlyCoupledService()
    {
        // Hardcoded instantiation of concrete classes
        _produtoRepo = new RepositorioProduto();
        _pedidoRepo = new RepositorioPedido();
        _clienteRepo = new RepositorioCliente();
        _emailNotification = new HardcodedNotificationService("email", true);
        _smsNotification = new HardcodedNotificationService("sms", false);
        _instantiationService = new DirectInstantiationService();
    }

    // Alternative constructor that still violates DIP by requiring concrete types
    public TightlyCoupledService(
        RepositorioProduto produtoRepo, 
        RepositorioPedido pedidoRepo,
        RepositorioCliente clienteRepo,
        HardcodedNotificationService emailService,
        HardcodedNotificationService smsService,
        DirectInstantiationService instantiationService)
    {
        _produtoRepo = produtoRepo ?? new RepositorioProduto();
        _pedidoRepo = pedidoRepo ?? new RepositorioPedido();
        _clienteRepo = clienteRepo ?? new RepositorioCliente();
        _emailNotification = emailService ?? new HardcodedNotificationService("email");
        _smsNotification = smsService ?? new HardcodedNotificationService("sms");
        _instantiationService = instantiationService ?? new DirectInstantiationService();
    }

    // Product operations tightly coupled to concrete repository
    public async Task<Produto> CreateAndSaveProduct(string categoria, string nome, string descricao, decimal preco, int estoque)
    {
        // Direct dependency on concrete instantiation service
        var produto = _instantiationService.CreateProductByCategory(categoria, nome, descricao, preco, estoque);
        
        // Direct dependency on concrete repository
        await _produtoRepo.AdicionarAsync(produto);
        
        // Direct dependency on concrete notification service
        await _emailNotification.EnviarNotificacao($"Produto criado: {nome}", "admin@ecommerce.com");
        
        // Hardcoded logging instead of using abstraction
        Console.WriteLine($"Product {nome} created and saved to concrete repository");
        
        return produto;
    }

    public async Task<List<Produto>> GetAllProductsWithNotification(string adminEmail)
    {
        // Direct call to concrete repository
        var produtos = await _produtoRepo.ObterTodosAsync();
        var produtosList = produtos.ToList();
        
        // Direct call to concrete notification service
        await _emailNotification.EnviarNotificacao($"Retrieved {produtosList.Count} products", adminEmail);
        
        // Hardcoded business logic
        if (produtosList.Count > 100)
        {
            await _smsNotification.EnviarNotificacao("High product count alert", "+1234567890");
        }
        
        return produtosList;
    }

    public async Task UpdateProductWithNotifications(Guid productId, string nome, string descricao, decimal preco, int estoque)
    {
        // Direct dependency on concrete repository
        var produto = await _produtoRepo.ObterPorIdAsync(productId);
        if (produto == null)
        {
            throw new InvalidOperationException("Product not found");
        }

        // Direct instantiation instead of using factory or abstraction
        var produtoAtualizado = new Produto(nome, descricao, new Dinheiro(preco), estoque, produto.Categoria);
        
        // Direct call to concrete repository
        await _produtoRepo.AtualizarAsync(produtoAtualizado);
        
        // Multiple direct calls to concrete notification services
        await _emailNotification.EnviarNotificacao($"Product {nome} updated", "admin@ecommerce.com");
        await _smsNotification.EnviarNotificacao($"Product updated: {nome}", "+1234567890");
        
        // Hardcoded logging
        Console.WriteLine($"Product {productId} updated in concrete repository");
    }

    // Order operations with tight coupling
    public async Task<Pedido> CreateOrderWithCustomerValidation(string customerName, string customerEmail, string customerPhone, string customerAddress)
    {
        // Direct instantiation of customer using concrete service
        var cliente = _instantiationService.CreateIndividualCustomer(customerName, customerEmail, customerPhone, customerAddress);
        
        // Direct call to concrete repository
        await _clienteRepo.AdicionarAsync(cliente);
        
        // Direct instantiation of order
        var pedido = new Pedido(cliente.Id);
        
        // Direct call to concrete repository
        await _pedidoRepo.AdicionarAsync(pedido);
        
        // Direct calls to concrete notification services
        await _emailNotification.EnviarNotificacao($"Order created for {customerName}", customerEmail);
        await _emailNotification.EnviarNotificacao($"New order {pedido.Id}", "admin@ecommerce.com");
        
        return pedido;
    }

    public async Task ProcessOrderWithTightCoupling(Guid orderId, List<(Guid productId, int quantity)> items)
    {
        // Direct call to concrete repository
        var pedido = await _pedidoRepo.ObterPorIdAsync(orderId);
        if (pedido == null)
        {
            throw new InvalidOperationException("Order not found");
        }

        foreach (var (productId, quantity) in items)
        {
            // Direct call to concrete repository
            var produto = await _produtoRepo.ObterPorIdAsync(productId);
            if (produto == null)
            {
                continue;
            }

            // Direct call to domain object
            pedido.AdicionarItem(produto, quantity);
            
            // Direct notification for each item
            await _emailNotification.EnviarNotificacao($"Item added: {produto.Nome}", "admin@ecommerce.com");
        }

        // Direct call to concrete repository for update
        await _pedidoRepo.AtualizarAsync(pedido);
        
        // Direct call to confirm order
        pedido.ConfirmarPedido();
        await _pedidoRepo.AtualizarAsync(pedido);
        
        // Multiple direct notification calls
        await _emailNotification.EnviarNotificacao($"Order {orderId} confirmed", "admin@ecommerce.com");
        await _smsNotification.EnviarNotificacao($"Order confirmed", "+1234567890");
    }

    // Method that demonstrates extreme tight coupling
    public async Task CompleteOrderWorkflow(string customerName, string customerEmail, List<(string categoria, string nome, decimal preco, int quantidade)> items)
    {
        // Direct instantiation everywhere
        var cliente = new Cliente(customerName, new Email(customerEmail), "123456789", "Default Address");
        await _clienteRepo.AdicionarAsync(cliente);
        
        var pedido = new Pedido(cliente.Id);
        await _pedidoRepo.AdicionarAsync(pedido);
        
        foreach (var (categoria, nome, preco, quantidade) in items)
        {
            // Direct product creation without factory
            var produto = new Produto(nome, $"Description for {nome}", new Dinheiro(preco), quantidade * 2, categoria);
            await _produtoRepo.AdicionarAsync(produto);
            
            pedido.AdicionarItem(produto, quantidade);
            
            // Direct notification for each item
            await _emailNotification.EnviarNotificacao($"Added {nome} to order", customerEmail);
        }
        
        await _pedidoRepo.AtualizarAsync(pedido);
        pedido.ConfirmarPedido();
        await _pedidoRepo.AtualizarAsync(pedido);
        pedido.ConcluirPedido();
        await _pedidoRepo.AtualizarAsync(pedido);
        
        // Final notifications using concrete services
        await _emailNotification.EnviarNotificacao($"Order completed for {customerName}", customerEmail);
        await _smsNotification.EnviarNotificacao("Order completed", "123456789");
        await _emailNotification.EnviarNotificacao($"Order {pedido.Id} completed", "admin@ecommerce.com");
        
        Console.WriteLine($"Complete workflow finished for {customerName}");
    }

    // Utility methods that show problems of tight coupling
    public async Task SendBulkNotifications(List<string> emails, string message)
    {
        // Hardcoded to use concrete email service only
        foreach (var email in emails)
        {
            await _emailNotification.EnviarNotificacao(message, email);
            // Hardcoded delay
            await Task.Delay(100);
        }
    }

    public async Task<int> GetRepositoryStats()
    {
        // Direct access to concrete repositories
        var produtos = await _produtoRepo.ObterTodosAsync();
        var pedidos = await _pedidoRepo.ObterTodosAsync();
        var clientes = await _clienteRepo.ObterTodosAsync();
        
        var totalItems = produtos.Count() + pedidos.Count() + clientes.Count();
        
        // Hardcoded notification
        await _emailNotification.EnviarNotificacao($"Repository stats: {totalItems} total items", "admin@ecommerce.com");
        
        return totalItems;
    }

    // Method that shows how difficult testing becomes with tight coupling
    public async Task<bool> ValidateSystemIntegrity()
    {
        try
        {
            // All these calls are tightly coupled to concrete implementations
            var produtos = await _produtoRepo.ObterTodosAsync();
            var pedidos = await _pedidoRepo.ObterTodosAsync();
            var clientes = await _clienteRepo.ObterTodosAsync();
            
            // Hardcoded validation logic
            var isValid = produtos.Any() && pedidos.Any() && clientes.Any();
            
            var message = isValid ? "System integrity OK" : "System integrity FAILED";
            await _emailNotification.EnviarNotificacao(message, "admin@ecommerce.com");
            
            return isValid;
        }
        catch (Exception ex)
        {
            // Hardcoded error handling
            await _emailNotification.EnviarNotificacao($"System validation error: {ex.Message}", "admin@ecommerce.com");
            return false;
        }
    }

    // Method that creates multiple dependencies in a single operation
    public async Task InitializeSystemWithSampleData()
    {
        // Create sample customer using concrete service
        var cliente = _instantiationService.CreateIndividualCustomer("João Silva", "joao@email.com", "123456789", "Rua A, 123");
        await _clienteRepo.AdicionarAsync(cliente);
        
        // Create sample products using concrete service
        var produto1 = _instantiationService.CreateElectronicsProduct("Smartphone", "Latest model", 999.99m, 10);
        var produto2 = _instantiationService.CreateBookProduct("Clean Code", "Programming book", 45.99m, 5);
        
        await _produtoRepo.AdicionarAsync(produto1);
        await _produtoRepo.AdicionarAsync(produto2);
        
        // Create sample order
        var pedido = new Pedido(cliente.Id);
        pedido.AdicionarItem(produto1, 1);
        pedido.AdicionarItem(produto2, 2);
        
        await _pedidoRepo.AdicionarAsync(pedido);
        
        // Send notifications using concrete services
        await _emailNotification.EnviarNotificacao("Sample data initialized", "admin@ecommerce.com");
        await _smsNotification.EnviarNotificacao("System ready", "+1234567890");
        
        Console.WriteLine("System initialized with sample data using concrete dependencies");
    }
}