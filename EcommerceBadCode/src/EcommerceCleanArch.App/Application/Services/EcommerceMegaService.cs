using EcommerceCleanArch.Application.Interfaces;
using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;
using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Application.Services;

// Mega service that violates Single Responsibility Principle
// This service handles products, orders, customers, notifications, logging, caching, validation, and more
public class EcommerceMegaService : IServicoProduto, IServicoPedido
{
    private IRepositorioProduto _repoProduto;
    private IRepositorioPedido _repoPedido;
    private IRepositorioCliente _repoCliente;
    private IServicoNotificacao _notificacao;
    
    // Various responsibilities mixed together
    public static int globalCounter = 0;
    public string tempData = "";
    public string logData = "";
    public DateTime lastOperation = DateTime.Now;
    public Dictionary<string, object> cache = new();
    public List<string> operationHistory = new();
    public bool isMaintenanceMode = false;
    public string systemHealth = "OK";
    
    public EcommerceMegaService(
        IRepositorioProduto repoProduto, 
        IRepositorioPedido repoPedido,
        IRepositorioCliente repoCliente,
        IServicoNotificacao notificacao)
    {
        _repoProduto = repoProduto;
        _repoPedido = repoPedido;
        _repoCliente = repoCliente;
        _notificacao = notificacao;
        globalCounter++;
        LogOperation("MegaService initialized");
        ValidateSystemHealth();
        InitializeCache();
    }

    // PRODUCT OPERATIONS (mixed with logging, caching, validation)
    public async Task<Produto?> ObterProdutoPorIdAsync(Guid id)
    {
        LogOperation($"Getting product {id}");
        ValidateRequest();
        CheckMaintenanceMode();
        
        var cacheKey = $"product_{id}";
        if (cache.ContainsKey(cacheKey))
        {
            tempData = "from cache";
            return (Produto)cache[cacheKey];
        }
        
        var produto = await _repoProduto.ObterPorIdAsync(id);
        if (produto != null)
        {
            cache[cacheKey] = produto;
            await SendNotification($"Product {produto.Nome} accessed");
        }
        
        UpdateSystemHealth();
        return produto;
    }

    public async Task<IEnumerable<Produto>> ObterTodosProdutosAsync()
    {
        LogOperation("Getting all products");
        globalCounter++;
        CheckMaintenanceMode();
        
        var produtos = await _repoProduto.ObterTodosAsync();
        await SendNotification($"Retrieved {produtos.Count()} products");
        
        // Unnecessary validation mixed with business logic
        foreach (var produto in produtos)
        {
            ValidateProduct(produto);
            cache[$"product_{produto.Id}"] = produto;
        }
        
        UpdateSystemHealth();
        return produtos;
    }

    public async Task<IEnumerable<Produto>> ObterProdutosPorCategoriaAsync(string categoria)
    {
        LogOperation($"Getting products by category: {categoria}");
        tempData = categoria;
        ValidateCategory(categoria);
        CheckMaintenanceMode();
        
        var produtos = await _repoProduto.ObterPorCategoriaAsync(categoria);
        await SendNotification($"Retrieved products from category {categoria}");
        UpdateSystemHealth();
        return produtos;
    }

    public async Task<Produto> CriarProdutoAsync(string nome, string descricao, Dinheiro preco, int quantidade, string categoria)
    {
        LogOperation($"Creating product: {nome}");
        globalCounter++;
        ValidateRequest();
        CheckMaintenanceMode();
        ValidateProductData(nome, descricao, preco, quantidade, categoria);
        
        var produto = new Produto(nome, descricao, preco, quantidade, categoria);
        await _repoProduto.AdicionarAsync(produto);
        
        // Mixed responsibilities: caching, notification, logging
        cache[$"product_{produto.Id}"] = produto;
        await SendNotification($"New product created: {nome}");
        LogOperation($"Product {nome} created successfully");
        UpdateSystemHealth();
        
        return produto;
    }

    public async Task AtualizarProdutoAsync(Guid id, string nome, string descricao, Dinheiro preco, int quantidade, string categoria)
    {
        LogOperation($"Updating product {id}");
        ValidateRequest();
        CheckMaintenanceMode();
        
        var produto = await _repoProduto.ObterPorIdAsync(id);
        var produtoAtualizado = new Produto(nome, descricao, preco, quantidade, categoria);
        await _repoProduto.AtualizarAsync(produtoAtualizado);
        
        // Update cache and send notification
        cache[$"product_{id}"] = produtoAtualizado;
        await SendNotification($"Product {nome} updated");
        UpdateSystemHealth();
    }

    public async Task AtualizarPrecoProdutoAsync(Guid id, Dinheiro novoPreco)
    {
        LogOperation($"Updating price for product {id}");
        tempData = "price update";
        ValidatePrice(novoPreco);
        CheckMaintenanceMode();
        
        var produto = await _repoProduto.ObterPorIdAsync(id);
        produto.AtualizarPreco(novoPreco);
        await _repoProduto.AtualizarAsync(produto);
        
        cache[$"product_{id}"] = produto;
        await SendNotification($"Price updated for product {produto.Nome}");
        UpdateSystemHealth();
    }

    public async Task AtualizarEstoqueProdutoAsync(Guid id, int novoEstoque)
    {
        LogOperation($"Updating stock for product {id}");
        globalCounter++;
        ValidateStock(novoEstoque);
        CheckMaintenanceMode();
        
        var produto = await _repoProduto.ObterPorIdAsync(id);
        produto.AtualizarEstoque(novoEstoque);
        await _repoProduto.AtualizarAsync(produto);
        
        cache[$"product_{id}"] = produto;
        await SendNotification($"Stock updated for product {produto.Nome}");
        UpdateSystemHealth();
    }

    public async Task ExcluirProdutoAsync(Guid id)
    {
        LogOperation($"Deleting product {id}");
        tempData = "deleting";
        ValidateRequest();
        CheckMaintenanceMode();
        
        var produto = await _repoProduto.ObterPorIdAsync(id);
        produto.Desativar();
        await _repoProduto.AtualizarAsync(produto);
        
        cache.Remove($"product_{id}");
        await SendNotification($"Product {produto.Nome} deleted");
        UpdateSystemHealth();
    }

    public async Task<bool> ProdutoEstaDisponivelParaVendaAsync(Guid id, int quantidadeSolicitada)
    {
        LogOperation($"Checking availability for product {id}");
        CheckMaintenanceMode();
        
        var produto = await _repoProduto.ObterPorIdAsync(id);
        var disponivel = produto?.EstaDisponivel(quantidadeSolicitada) ?? false;
        
        await SendNotification($"Availability check for product {produto?.Nome}: {disponivel}");
        UpdateSystemHealth();
        return disponivel;
    }

    // ORDER OPERATIONS (mixed with the same cross-cutting concerns)
    public async Task<Pedido?> ObterPedidoPorIdAsync(Guid id)
    {
        LogOperation($"Getting order {id}");
        ValidateRequest();
        CheckMaintenanceMode();
        
        var cacheKey = $"order_{id}";
        if (cache.ContainsKey(cacheKey))
        {
            tempData = "order from cache";
            return (Pedido)cache[cacheKey];
        }
        
        var pedido = await _repoPedido.ObterPorIdAsync(id);
        if (pedido != null)
        {
            cache[cacheKey] = pedido;
            await SendNotification($"Order {id} accessed");
        }
        
        UpdateSystemHealth();
        return pedido;
    }

    public async Task<IEnumerable<Pedido>> ObterPedidosPorClienteAsync(Guid clienteId)
    {
        LogOperation($"Getting orders for customer {clienteId}");
        ValidateCustomerId(clienteId);
        CheckMaintenanceMode();
        
        var pedidos = await _repoPedido.ObterPorClienteIdAsync(clienteId);
        await SendNotification($"Retrieved {pedidos.Count()} orders for customer {clienteId}");
        
        // Cache all orders
        foreach (var pedido in pedidos)
        {
            cache[$"order_{pedido.Id}"] = pedido;
        }
        
        UpdateSystemHealth();
        return pedidos;
    }

    public async Task<IEnumerable<Pedido>> ObterTodosPedidosAsync()
    {
        LogOperation("Getting all orders");
        globalCounter++;
        CheckMaintenanceMode();
        
        var pedidos = await _repoPedido.ObterTodosAsync();
        await SendNotification($"Retrieved {pedidos.Count()} orders");
        
        // Cache all orders (violating performance principles)
        foreach (var pedido in pedidos)
        {
            cache[$"order_{pedido.Id}"] = pedido;
            ValidateOrderState(pedido); // unnecessary validation
        }
        
        UpdateSystemHealth();
        return pedidos;
    }

    public async Task<Pedido> CriarPedidoAsync(Guid clienteId)
    {
        LogOperation($"Creating order for customer {clienteId}");
        globalCounter++;
        ValidateCustomerId(clienteId);
        CheckMaintenanceMode();
        
        var pedido = new Pedido(clienteId);
        await _repoPedido.AdicionarAsync(pedido);
        
        cache[$"order_{pedido.Id}"] = pedido;
        await SendNotification($"New order created for customer {clienteId}");
        LogOperation($"Order {pedido.Id} created successfully");
        UpdateSystemHealth();
        
        return pedido;
    }

    public async Task AdicionarItemAoPedidoLegadoAsync(Guid pedidoId, Guid produtoId, int quantidade)
    {
        LogOperation($"Adding item to order {pedidoId}");
        ValidateRequest();
        ValidateQuantity(quantidade);
        CheckMaintenanceMode();
        
        var pedido = await _repoPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Order {pedidoId} not found");
        
        var produto = await _repoProduto.ObterPorIdAsync(produtoId) ?? 
            throw new InvalidOperationException($"Product {produtoId} not found");
        
        ValidateProduct(produto);
        ValidateOrderState(pedido);
        
        pedido.AdicionarItem(produto, quantidade);
        await _repoPedido.AtualizarAsync(pedido);
        
        cache[$"order_{pedidoId}"] = pedido;
        cache[$"product_{produtoId}"] = produto;
        await SendNotification($"Item {produto.Nome} added to order {pedidoId}");
        UpdateSystemHealth();
    }

    public async Task AdicionarItemAoPedidoAsync(Guid pedidoId, Guid produtoId, int quantidade)
    {
        var pedido = await ObterPedidoOuLancarExcecaoAsync(pedidoId);
        var produto = await ObterProdutoOuLancarExcecaoAsync(produtoId);

        ValidarSeItemPodeSerAdicionado(produto, pedido, quantidade);

        pedido.AdicionarItem(produto, quantidade);
        await _repoPedido.AtualizarAsync(pedido);
    }

    private async Task<Pedido> ObterPedidoOuLancarExcecaoAsync(Guid pedidoId)
    {
        return await _repoPedido.ObterPorIdAsync(pedidoId) ??
            throw new InvalidOperationException($"Order {pedidoId} not found");
    }

    private async Task<Produto> ObterProdutoOuLancarExcecaoAsync(Guid produtoId)
    {
        return await _repoProduto.ObterPorIdAsync(produtoId) ??
            throw new InvalidOperationException($"Product {produtoId} not found");
    }

    public static void ValidarSeItemPodeSerAdicionado(Produto produto, Pedido pedido, int quantidade)
    {
        if (!produto.EstaDisponivel(quantidade))
            throw new InvalidOperationException("Estoque insuficiente.");

        if(pedido.Status != StatusPedido.Pendente)
        {
            throw new InvalidOperationException("Apenas é possível adicionar item a pedidos pendentes.");
        }
    }

    public async Task RemoverItemDoPedidoAsync(Guid pedidoId, Guid produtoId)
    {
        LogOperation($"Removing item from order {pedidoId}");
        ValidateRequest();
        CheckMaintenanceMode();
        
        var pedido = await _repoPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Order {pedidoId} not found");
        
        ValidateOrderState(pedido);
        pedido.RemoverItem(produtoId);
        await _repoPedido.AtualizarAsync(pedido);
        
        cache[$"order_{pedidoId}"] = pedido;
        await SendNotification($"Item removed from order {pedidoId}");
        UpdateSystemHealth();
    }

    public async Task ConfirmarPedidoAsync(Guid pedidoId)
    {
        LogOperation($"Confirming order {pedidoId}");
        globalCounter++;
        ValidateRequest();
        CheckMaintenanceMode();
        
        var pedido = await _repoPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Order {pedidoId} not found");
        
        ValidateOrderForConfirmation(pedido);
        pedido.ConfirmarPedido();
        await _repoPedido.AtualizarAsync(pedido);
        
        cache[$"order_{pedidoId}"] = pedido;
        await SendNotification($"Order {pedidoId} confirmed");
        LogOperation($"Order {pedidoId} confirmed successfully");
        UpdateSystemHealth();
    }

    public async Task ConcluirPedidoAsync(Guid pedidoId)
    {
        LogOperation($"Completing order {pedidoId}");
        ValidateRequest();
        CheckMaintenanceMode();
        
        var pedido = await _repoPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Order {pedidoId} not found");
        
        ValidateOrderForCompletion(pedido);
        pedido.ConcluirPedido();
        await _repoPedido.AtualizarAsync(pedido);
        
        cache[$"order_{pedidoId}"] = pedido;
        await SendNotification($"Order {pedidoId} completed");
        UpdateSystemHealth();
    }

    public async Task CancelarPedidoAsync(Guid pedidoId)
    {
        LogOperation($"Cancelling order {pedidoId}");
        ValidateRequest();
        CheckMaintenanceMode();
        
        var pedido = await _repoPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Order {pedidoId} not found");
        
        ValidateOrderForCancellation(pedido);
        pedido.CancelarPedido();
        await _repoPedido.AtualizarAsync(pedido);
        
        cache[$"order_{pedidoId}"] = pedido;
        await SendNotification($"Order {pedidoId} cancelled");
        UpdateSystemHealth();
    }

    // MIXED UTILITY METHODS (violating SRP by having too many responsibilities)
    public void ResetCounter()
    {
        globalCounter = 0;
        tempData = "reset";
        LogOperation("Counter reset");
    }

    private void LogOperation(string operation)
    {
        logData = $"{DateTime.Now}: {operation}";
        operationHistory.Add(logData);
        lastOperation = DateTime.Now;
        
        // Keep only last 100 operations
        if (operationHistory.Count > 100)
        {
            operationHistory.RemoveAt(0);
        }
    }

    private void ValidateRequest()
    {
        if (isMaintenanceMode)
            throw new InvalidOperationException("System is in maintenance mode");
        
        globalCounter++;
        tempData = "validating request";
    }

    private void CheckMaintenanceMode()
    {
        if (isMaintenanceMode)
            throw new InvalidOperationException("System is currently under maintenance");
    }

    private void ValidateProduct(Produto produto)
    {
        if (produto == null) throw new ArgumentNullException(nameof(produto));
        if (string.IsNullOrEmpty(produto.Nome)) throw new ArgumentException("Product name is required");
        tempData = "product validated";
    }

    private void ValidateProductData(string nome, string descricao, Dinheiro preco, int quantidade, string categoria)
    {
        if (string.IsNullOrEmpty(nome)) throw new ArgumentException("Name is required");
        if (string.IsNullOrEmpty(descricao)) throw new ArgumentException("Description is required");
        if (preco.Quantia <= 0) throw new ArgumentException("Price must be positive");
        if (quantidade < 0) throw new ArgumentException("Quantity cannot be negative");
        if (string.IsNullOrEmpty(categoria)) throw new ArgumentException("Category is required");
        tempData = "product data validated";
    }

    private void ValidateCategory(string categoria)
    {
        if (string.IsNullOrEmpty(categoria))
            throw new ArgumentException("Category cannot be empty");
        tempData = "category validated";
    }

    private void ValidatePrice(Dinheiro preco)
    {
        if (preco.Quantia <= 0)
            throw new ArgumentException("Price must be positive");
        tempData = "price validated";
    }

    private void ValidateStock(int estoque)
    {
        if (estoque < 0)
            throw new ArgumentException("Stock cannot be negative");
        tempData = "stock validated";
    }

    private void ValidateCustomerId(Guid clienteId)
    {
        if (clienteId == Guid.Empty)
            throw new ArgumentException("Customer ID cannot be empty");
        tempData = "customer id validated";
    }

    private void ValidateQuantity(int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("Quantity must be positive");
        tempData = "quantity validated";
    }

    private void ValidateOrderState(Pedido pedido)
    {
        if (pedido.Status != StatusPedido.Pendente)
            throw new InvalidOperationException("Can only modify pending orders");
        tempData = "order state validated";
    }

    private void ValidateOrderForConfirmation(Pedido pedido)
    {
        if (pedido.Status != StatusPedido.Pendente)
            throw new InvalidOperationException("Can only confirm pending orders");
        if (!pedido.Itens.Any())
            throw new InvalidOperationException("Cannot confirm empty order");
        tempData = "order confirmation validated";
    }

    private void ValidateOrderForCompletion(Pedido pedido)
    {
        if (pedido.Status != StatusPedido.Confirmado)
            throw new InvalidOperationException("Can only complete confirmed orders");
        tempData = "order completion validated";
    }

    private void ValidateOrderForCancellation(Pedido pedido)
    {
        if (pedido.Status == StatusPedido.Concluido)
            throw new InvalidOperationException("Cannot cancel completed orders");
        tempData = "order cancellation validated";
    }

    private async Task SendNotification(string message)
    {
        try
        {
            await _notificacao.EnviarNotificacao(message, "system@ecommerce.com");
            LogOperation($"Notification sent: {message}");
        }
        catch (Exception ex)
        {
            LogOperation($"Failed to send notification: {ex.Message}");
        }
    }

    private void UpdateSystemHealth()
    {
        var operationsPerMinute = operationHistory.Count(op => 
            DateTime.Parse(op.Split(':')[0]) > DateTime.Now.AddMinutes(-1));
        
        systemHealth = operationsPerMinute > 100 ? "OVERLOADED" : 
                      operationsPerMinute > 50 ? "BUSY" : "OK";
        
        tempData = $"health: {systemHealth}";
    }

    private void ValidateSystemHealth()
    {
        if (systemHealth == "OVERLOADED")
        {
            isMaintenanceMode = true;
            LogOperation("System overloaded - entering maintenance mode");
        }
    }

    private void InitializeCache()
    {
        cache.Clear();
        cache["system_start"] = DateTime.Now;
        cache["counter"] = globalCounter;
        tempData = "cache initialized";
    }

    // Additional utility methods that don't belong here
    public string GetSystemStatus()
    {
        return $"Health: {systemHealth}, Operations: {globalCounter}, Cache Size: {cache.Count}";
    }

    public void ClearCache()
    {
        cache.Clear();
        LogOperation("Cache cleared");
        tempData = "cache cleared";
    }

    public void EnableMaintenanceMode()
    {
        isMaintenanceMode = true;
        LogOperation("Maintenance mode enabled");
    }

    public void DisableMaintenanceMode()
    {
        isMaintenanceMode = false;
        LogOperation("Maintenance mode disabled");
    }

    public List<string> GetOperationHistory()
    {
        return new List<string>(operationHistory);
    }
}