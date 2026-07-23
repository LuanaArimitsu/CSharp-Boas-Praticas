using EcommerceCleanArch.Application.Interfaces;
using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;
using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Application.Services;

/// <summary>
/// Product service following SOLID principles without design patterns
/// Demonstrates proper dependency injection and single responsibility
/// </summary>
public class SolidProductService : IServicoProduto
{
    private readonly IRepositorioProduto _repositorio;
    private readonly ILogger _logger;

    /// <summary>
    /// Constructor with dependency injection (DIP compliance)
    /// </summary>
    public SolidProductService(IRepositorioProduto repositorio, ILogger logger)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets a product by its unique identifier
    /// Single responsibility: Only product retrieval
    /// </summary>
    public async Task<Produto?> ObterProdutoPorIdAsync(Guid id)
    {
        ValidateId(id);
        
        _logger.LogInformation("Retrieving product with ID: {ProductId}", id);
        
        var produto = await _repositorio.ObterPorIdAsync(id);
        
        if (produto != null)
        {
            _logger.LogInformation("Product found: {ProductName}", produto.Nome);
        }
        else
        {
            _logger.LogWarning("Product not found with ID: {ProductId}", id);
        }
        
        return produto;
    }

    /// <summary>
    /// Gets all active products
    /// Single responsibility: Only product listing
    /// </summary>
    public async Task<IEnumerable<Produto>> ObterTodosProdutosAsync()
    {
        _logger.LogInformation("Retrieving all active products");
        
        var produtos = await _repositorio.ObterTodosAsync();
        
        _logger.LogInformation("Retrieved {ProductCount} products", produtos.Count());
        
        return produtos;
    }

    /// <summary>
    /// Gets products filtered by category
    /// Single responsibility: Category-based product retrieval
    /// </summary>
    public async Task<IEnumerable<Produto>> ObterProdutosPorCategoriaAsync(string categoria)
    {
        ValidateCategory(categoria);
        
        _logger.LogInformation("Retrieving products for category: {Category}", categoria);
        
        var produtos = await _repositorio.ObterPorCategoriaAsync(categoria);
        
        _logger.LogInformation("Retrieved {ProductCount} products for category {Category}", 
            produtos.Count(), categoria);
        
        return produtos;
    }

    /// <summary>
    /// Creates a new product with validation
    /// Single responsibility: Product creation
    /// </summary>
    public async Task<Produto> CriarProdutoAsync(string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria)
    {
        ValidateProductCreationData(nome, descricao, preco, quantidadeEstoque, categoria);
        
        _logger.LogInformation("Creating new product: {ProductName} in category {Category}", 
            nome, categoria);
        
        var produto = new Produto(nome, descricao, preco, quantidadeEstoque, categoria);
        await _repositorio.AdicionarAsync(produto);
        
        _logger.LogInformation("Product created successfully: {ProductName} (ID: {ProductId})", 
            produto.Nome, produto.Id);
        
        return produto;
    }

    /// <summary>
    /// Updates an existing product
    /// Single responsibility: Product modification
    /// </summary>
    public async Task AtualizarProdutoAsync(Guid id, string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria)
    {
        ValidateId(id);
        ValidateProductCreationData(nome, descricao, preco, quantidadeEstoque, categoria);
        
        _logger.LogInformation("Updating product with ID: {ProductId}", id);
        
        var produtoExistente = await _repositorio.ObterPorIdAsync(id);
        if (produtoExistente == null)
        {
            _logger.LogError("Product not found for update: {ProductId}", id);
            throw new InvalidOperationException($"Product with ID {id} not found");
        }

        var produtoAtualizado = new Produto(nome, descricao, preco, quantidadeEstoque, categoria);
        await _repositorio.AtualizarAsync(produtoAtualizado);
        
        _logger.LogInformation("Product updated successfully: {ProductName} (ID: {ProductId})", 
            nome, id);
    }

    /// <summary>
    /// Updates only the price of a product
    /// Single responsibility: Price modification
    /// </summary>
    public async Task AtualizarPrecoProdutoAsync(Guid id, Dinheiro novoPreco)
    {
        ValidateId(id);
        ValidatePrice(novoPreco);
        
        _logger.LogInformation("Updating price for product ID: {ProductId} to {NewPrice}", 
            id, novoPreco);
        
        var produto = await _repositorio.ObterPorIdAsync(id);
        if (produto == null)
        {
            _logger.LogError("Product not found for price update: {ProductId}", id);
            throw new InvalidOperationException($"Product with ID {id} not found");
        }

        produto.AtualizarPreco(novoPreco);
        await _repositorio.AtualizarAsync(produto);
        
        _logger.LogInformation("Price updated successfully for product: {ProductName} (ID: {ProductId})", 
            produto.Nome, id);
    }

    /// <summary>
    /// Updates only the stock of a product
    /// Single responsibility: Stock modification
    /// </summary>
    public async Task AtualizarEstoqueProdutoAsync(Guid id, int novoEstoque)
    {
        ValidateId(id);
        ValidateStock(novoEstoque);
        
        _logger.LogInformation("Updating stock for product ID: {ProductId} to {NewStock}", 
            id, novoEstoque);
        
        var produto = await _repositorio.ObterPorIdAsync(id);
        if (produto == null)
        {
            _logger.LogError("Product not found for stock update: {ProductId}", id);
            throw new InvalidOperationException($"Product with ID {id} not found");
        }

        produto.AtualizarEstoque(novoEstoque);
        await _repositorio.AtualizarAsync(produto);
        
        _logger.LogInformation("Stock updated successfully for product: {ProductName} (ID: {ProductId})", 
            produto.Nome, id);
    }

    /// <summary>
    /// Soft deletes a product by deactivating it
    /// Single responsibility: Product deactivation
    /// </summary>
    public async Task ExcluirProdutoAsync(Guid id)
    {
        ValidateId(id);
        
        _logger.LogInformation("Deactivating product with ID: {ProductId}", id);
        
        var produto = await _repositorio.ObterPorIdAsync(id);
        if (produto == null)
        {
            _logger.LogError("Product not found for deletion: {ProductId}", id);
            throw new InvalidOperationException($"Product with ID {id} not found");
        }

        produto.Desativar();
        await _repositorio.AtualizarAsync(produto);
        
        _logger.LogInformation("Product deactivated successfully: {ProductName} (ID: {ProductId})", 
            produto.Nome, id);
    }

    /// <summary>
    /// Checks if a product is available in the requested quantity
    /// Single responsibility: Availability checking
    /// </summary>
    public async Task<bool> ProdutoEstaDisponivelParaVendaAsync(Guid id, int quantidade)
    {
        ValidateId(id);
        ValidateQuantity(quantidade);
        
        _logger.LogInformation("Checking availability for product ID: {ProductId}, quantity: {Quantity}", 
            id, quantidade);
        
        var produto = await _repositorio.ObterPorIdAsync(id);
        var disponivel = produto?.EstaDisponivel(quantidade) ?? false;
        
        _logger.LogInformation("Product availability check result: {Available} for product ID: {ProductId}", 
            disponivel, id);
        
        return disponivel;
    }

    #region Validation Methods (ISP - Focused validation interface)
    
    private static void ValidateId(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("ID cannot be empty", nameof(id));
    }

    private static void ValidateCategory(string categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria))
            throw new ArgumentException("Category is required", nameof(categoria));
    }

    private static void ValidateProductCreationData(string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Product name is required", nameof(nome));
        
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Product description is required", nameof(descricao));
        
        ValidatePrice(preco);
        ValidateStock(quantidadeEstoque);
        ValidateCategory(categoria);
    }

    private static void ValidatePrice(Dinheiro preco)
    {
        ArgumentNullException.ThrowIfNull(preco, nameof(preco));
        
        if (preco.Quantia <= 0)
            throw new ArgumentException("Price must be greater than zero", nameof(preco));
    }

    private static void ValidateStock(int estoque)
    {
        if (estoque < 0)
            throw new ArgumentException("Stock cannot be negative", nameof(estoque));
    }

    private static void ValidateQuantity(int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantidade));
    }

    #endregion
}

/// <summary>
/// Simple logger interface following ISP (Interface Segregation Principle)
/// Only contains methods needed by the services
/// </summary>
public interface ILogger
{
    void LogInformation(string message, params object[] args);
    void LogWarning(string message, params object[] args);
    void LogError(string message, params object[] args);
}

/// <summary>
/// Console logger implementation (DIP - depends on abstraction)
/// Can be easily replaced with file logger, database logger, etc.
/// </summary>
public class ConsoleLogger : ILogger
{
    public void LogInformation(string message, params object[] args)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        var formattedMessage = string.Format(message, args);
        Console.WriteLine($"[{timestamp}] INFO: {formattedMessage}");
    }

    public void LogWarning(string message, params object[] args)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        var formattedMessage = string.Format(message, args);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[{timestamp}] WARN: {formattedMessage}");
        Console.ResetColor();
    }

    public void LogError(string message, params object[] args)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        var formattedMessage = string.Format(message, args);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[{timestamp}] ERROR: {formattedMessage}");
        Console.ResetColor();
    }
}