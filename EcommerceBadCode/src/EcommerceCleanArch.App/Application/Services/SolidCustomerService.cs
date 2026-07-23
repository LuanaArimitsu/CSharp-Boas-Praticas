using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;
using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Application.Services;

/// <summary>
/// Customer service interface following ISP (Interface Segregation Principle)
/// Only contains customer-specific operations
/// </summary>
public interface ICustomerService
{
    Task<Cliente?> GetCustomerByIdAsync(Guid id);
    Task<IEnumerable<Cliente>> GetAllCustomersAsync();
    Task<Cliente> CreateCustomerAsync(string name, string email, string phone, string address);
    Task UpdateCustomerAsync(Guid id, string name, string email, string phone, string address);
    Task<bool> CustomerExistsAsync(Guid id);
}

/// <summary>
/// Customer service following SOLID principles without design patterns
/// SRP: Only handles customer-related operations
/// DIP: Depends on abstractions (interfaces)
/// OCP: Extensible through inheritance (can be extended)
/// LSP: Any implementation can substitute this one
/// ISP: Interface contains only relevant methods
/// </summary>
public class SolidCustomerService : ICustomerService
{
    private readonly IRepositorioCliente _repositorio;
    private readonly ILogger _logger;

    /// <summary>
    /// Constructor with dependency injection (DIP compliance)
    /// </summary>
    public SolidCustomerService(IRepositorioCliente repositorio, ILogger logger)
    {
        _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets a customer by their unique identifier
    /// </summary>
    public async Task<Cliente?> GetCustomerByIdAsync(Guid id)
    {
        ValidateId(id);
        
        _logger.LogInformation("Retrieving customer with ID: {CustomerId}", id);
        
        var cliente = await _repositorio.ObterPorIdAsync(id);
        
        if (cliente != null)
        {
            _logger.LogInformation("Customer found: {CustomerName}", cliente.Nome);
        }
        else
        {
            _logger.LogWarning("Customer not found with ID: {CustomerId}", id);
        }
        
        return cliente;
    }

    /// <summary>
    /// Gets all customers
    /// </summary>
    public async Task<IEnumerable<Cliente>> GetAllCustomersAsync()
    {
        _logger.LogInformation("Retrieving all customers");
        
        var clientes = await _repositorio.ObterTodosAsync();
        
        _logger.LogInformation("Retrieved {CustomerCount} customers", clientes.Count());
        
        return clientes;
    }

    /// <summary>
    /// Creates a new customer with validation
    /// </summary>
    public async Task<Cliente> CreateCustomerAsync(string name, string email, string phone, string address)
    {
        ValidateCustomerData(name, email, phone, address);
        
        _logger.LogInformation("Creating new customer: {CustomerName}", name);
        
        var emailValue = new Email(email);
        var cliente = new Cliente(name, emailValue, phone, address);
        
        await _repositorio.AdicionarAsync(cliente);
        
        _logger.LogInformation("Customer created successfully: {CustomerName} (ID: {CustomerId})", 
            cliente.Nome, cliente.Id);
        
        return cliente;
    }

    /// <summary>
    /// Updates an existing customer
    /// </summary>
    public async Task UpdateCustomerAsync(Guid id, string name, string email, string phone, string address)
    {
        ValidateId(id);
        ValidateCustomerData(name, email, phone, address);
        
        _logger.LogInformation("Updating customer with ID: {CustomerId}", id);
        
        var clienteExistente = await _repositorio.ObterPorIdAsync(id);
        if (clienteExistente == null)
        {
            _logger.LogError("Customer not found for update: {CustomerId}", id);
            throw new InvalidOperationException($"Customer with ID {id} not found");
        }

        var emailValue = new Email(email);
        var clienteAtualizado = new Cliente(name, emailValue, phone, address);
        
        await _repositorio.AtualizarAsync(clienteAtualizado);
        
        _logger.LogInformation("Customer updated successfully: {CustomerName} (ID: {CustomerId})", 
            name, id);
    }

    /// <summary>
    /// Checks if a customer exists
    /// </summary>
    public async Task<bool> CustomerExistsAsync(Guid id)
    {
        ValidateId(id);
        
        _logger.LogInformation("Checking if customer exists: {CustomerId}", id);
        
        var cliente = await _repositorio.ObterPorIdAsync(id);
        var exists = cliente != null;
        
        _logger.LogInformation("Customer existence check result: {Exists} for ID: {CustomerId}", 
            exists, id);
        
        return exists;
    }

    #region Validation Methods
    
    private static void ValidateId(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Customer ID cannot be empty", nameof(id));
    }

    private static void ValidateCustomerData(string name, string email, string phone, string address)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name is required", nameof(name));
        
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Customer email is required", nameof(email));
        
        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Customer phone is required", nameof(phone));
        
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Customer address is required", nameof(address));
        
        // Basic email validation (Email value object will do more thorough validation)
        if (!email.Contains("@"))
            throw new ArgumentException("Valid email address is required", nameof(email));
    }

    #endregion
}