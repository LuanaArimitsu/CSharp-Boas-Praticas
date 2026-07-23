# SCRIPTS-GUIDELINES: Clean Code Without SOLID Principles

## Overview

This version represents the **"Clean Code Stage"** (branch-web-no-solid) of the E-commerce Clean Architecture project evolution. It demonstrates clean, readable code that follows basic programming principles but **lacks architectural design principles** like SOLID.

## Purpose

This version serves as an **intermediate step** in teaching materials, showing:
- Clean code practices (naming, formatting, structure)
- Basic code organization and documentation
- **Limitations** of clean code without architectural principles
- Why clean code alone is **not enough** for maintainable software

## Key Characteristics

### ✅ What's GOOD (Clean Code Principles)
- Proper naming conventions
- Good formatting and structure
- Input validation
- Clear documentation
- Meaningful methods and classes
- Proper encapsulation

### ❌ What's MISSING (SOLID Principles)
- Services with multiple responsibilities
- Tight coupling between components
- Hardcoded dependencies
- Difficult to extend without modification
- Limited testability despite clean code

## Clean Code Improvements Over Bad Version

### 1. CLEAN ENTITY DESIGN

#### Product.cs (Clean but not SOLID)
```csharp
/// <summary>
/// Represents a product in the e-commerce system with proper validation and encapsulation
/// </summary>
public class Produto
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Nome { get; private set; }
    public string Descricao { get; private set; }
    public Dinheiro Preco { get; private set; }
    public int QuantidadeEstoque { get; private set; }
    public string Categoria { get; private set; }
    public DateTime CriadoEm { get; private set; } = DateTime.UtcNow;
    public bool EstaAtivo { get; private set; } = true;

    /// <summary>
    /// Creates a new product with validation
    /// </summary>
    public Produto(string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Product name cannot be null or empty", nameof(nome));
        
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Product description cannot be null or empty", nameof(descricao));
        
        if (preco == null)
            throw new ArgumentNullException(nameof(preco), "Product price cannot be null");
        
        if (quantidadeEstoque < 0)
            throw new ArgumentException("Stock quantity cannot be negative", nameof(quantidadeEstoque));
        
        if (string.IsNullOrWhiteSpace(categoria))
            throw new ArgumentException("Product category cannot be null or empty", nameof(categoria));

        Nome = nome;
        Descricao = descricao;
        Preco = preco;
        QuantidadeEstoque = quantidadeEstoque;
        Categoria = categoria;
    }

    /// <summary>
    /// Updates the product price with validation
    /// </summary>
    public void AtualizarPreco(Dinheiro novoPreco)
    {
        if (novoPreco == null)
            throw new ArgumentNullException(nameof(novoPreco), "New price cannot be null");
        
        Preco = novoPreco;
    }

    /// <summary>
    /// Updates the stock quantity with validation
    /// </summary>
    public void AtualizarEstoque(int novaQuantidade)
    {
        if (novaQuantidade < 0)
            throw new ArgumentException("Stock quantity cannot be negative", nameof(novaQuantidade));
        
        QuantidadeEstoque = novaQuantidade;
    }

    /// <summary>
    /// Deactivates the product
    /// </summary>
    public void Desativar() => EstaAtivo = false;

    /// <summary>
    /// Activates the product
    /// </summary>
    public void Ativar() => EstaAtivo = true;

    /// <summary>
    /// Checks if the product is available for the requested quantity
    /// </summary>
    public bool EstaDisponivel(int quantidadeSolicitada) => 
        EstaAtivo && QuantidadeEstoque >= quantidadeSolicitada;
}
```

**Clean Code Improvements:**
- ✅ Proper naming and formatting
- ✅ Comprehensive input validation
- ✅ Clear documentation
- ✅ Private setters for encapsulation
- ✅ Meaningful method names
- ✅ Defensive programming

### 2. CLEAN SERVICE IMPLEMENTATION (But Violates SRP)

#### SimpleProductService.cs
```csharp
/// <summary>
/// Provides product management functionality with clean implementation
/// Note: This service violates Single Responsibility Principle by handling multiple concerns
/// </summary>
public class SimpleProductService
{
    private readonly List<Produto> _products = new();
    private readonly List<Cliente> _customers = new();  // SRP Violation: Customer management in Product service
    private readonly List<Pedido> _orders = new();     // SRP Violation: Order management in Product service
    
    /// <summary>
    /// Creates a new product with proper validation and clean implementation
    /// </summary>
    public async Task<Produto> CreateProductAsync(string nome, string descricao, decimal preco, int quantidadeEstoque, string categoria)
    {
        // Clean validation logic
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Product name is required", nameof(nome));
        
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Product description is required", nameof(descricao));
        
        if (preco <= 0)
            throw new ArgumentException("Product price must be greater than zero", nameof(preco));
        
        if (quantidadeEstoque < 0)
            throw new ArgumentException("Stock quantity cannot be negative", nameof(quantidadeEstoque));
        
        if (string.IsNullOrWhiteSpace(categoria))
            throw new ArgumentException("Product category is required", nameof(categoria));

        // Clean object creation
        var produto = new Produto(nome, descricao, new Dinheiro(preco), quantidadeEstoque, categoria);
        
        // Clean storage logic
        _products.Add(produto);
        
        // Clean logging (though this could be extracted to a separate concern)
        await LogProductCreationAsync(produto);
        
        return produto;
    }
    
    /// <summary>
    /// Retrieves a product by ID with clean implementation
    /// </summary>
    public async Task<Produto?> GetProductByIdAsync(Guid productId)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("Product ID cannot be empty", nameof(productId));
        
        // Clean query logic
        var produto = _products.FirstOrDefault(p => p.Id == productId);
        
        // Clean logging
        if (produto != null)
        {
            await LogProductAccessAsync(produto);
        }
        
        return produto;
    }
    
    /// <summary>
    /// Creates a new customer - VIOLATES SRP (should be in separate service)
    /// </summary>
    public async Task<Cliente> CreateCustomerAsync(string name, string email, string phone, string address)
    {
        // Clean validation
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name is required", nameof(name));
        
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Customer email is required", nameof(email));
        
        // Clean object creation
        var customer = new Cliente(name, new Email(email), phone, address);
        
        // Clean storage
        _customers.Add(customer);
        
        // Clean logging
        await LogCustomerCreationAsync(customer);
        
        return customer;
    }
    
    /// <summary>
    /// Creates a new order - VIOLATES SRP (should be in separate service)
    /// </summary>
    public async Task<Pedido> CreateOrderAsync(Guid customerId, List<Guid> productIds)
    {
        // Clean validation
        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer ID cannot be empty", nameof(customerId));
        
        if (productIds == null || productIds.Count == 0)
            throw new ArgumentException("Product IDs are required", nameof(productIds));
        
        // Clean customer lookup
        var customer = _customers.FirstOrDefault(c => c.Id == customerId);
        if (customer == null)
            throw new InvalidOperationException($"Customer with ID {customerId} not found");
        
        // Clean product lookup
        var products = _products.Where(p => productIds.Contains(p.Id)).ToList();
        if (products.Count != productIds.Count)
            throw new InvalidOperationException("Some products were not found");
        
        // Clean order creation
        var order = new Pedido(customerId, products);
        
        // Clean storage
        _orders.Add(order);
        
        // Clean logging
        await LogOrderCreationAsync(order);
        
        return order;
    }
    
    // Clean helper methods (though they could be extracted)
    private async Task LogProductCreationAsync(Produto produto)
    {
        Console.WriteLine($"Product created: {produto.Nome} in category {produto.Categoria}");
        await Task.Delay(10); // Simulate async logging
    }
    
    private async Task LogProductAccessAsync(Produto produto)
    {
        Console.WriteLine($"Product accessed: {produto.Nome}");
        await Task.Delay(10); // Simulate async logging
    }
    
    private async Task LogCustomerCreationAsync(Cliente cliente)
    {
        Console.WriteLine($"Customer created: {cliente.Nome}");
        await Task.Delay(10); // Simulate async logging
    }
    
    private async Task LogOrderCreationAsync(Pedido pedido)
    {
        Console.WriteLine($"Order created: {pedido.Id} for customer {pedido.ClienteId}");
        await Task.Delay(10); // Simulate async logging
    }
}
```

**Clean Code Strengths:**
- ✅ Excellent documentation
- ✅ Comprehensive validation
- ✅ Clear method names
- ✅ Proper error handling
- ✅ Async/await usage
- ✅ Clean logic flow

**SOLID Violations:**
- ❌ **SRP Violation**: Handles products, customers, AND orders
- ❌ **Hard to test**: Too many responsibilities
- ❌ **Hard to maintain**: Changes to customer logic affect product service
- ❌ **Poor cohesion**: Unrelated functionalities mixed together

### 3. CLEAN NOTIFICATION SERVICE (But Violates OCP)

#### SimpleNotificationService.cs
```csharp
/// <summary>
/// Provides notification functionality with clean implementation
/// Note: This service violates Open/Closed Principle - adding new notification types requires modification
/// </summary>
public class SimpleNotificationService
{
    private readonly Dictionary<string, bool> _notificationSettings = new()
    {
        { "email", true },
        { "sms", true },
        { "push", false }
    };
    
    /// <summary>
    /// Sends a notification using the specified type with clean implementation
    /// </summary>
    public async Task SendNotificationAsync(string notificationType, string message, string recipient)
    {
        // Clean validation
        if (string.IsNullOrWhiteSpace(notificationType))
            throw new ArgumentException("Notification type is required", nameof(notificationType));
        
        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Message is required", nameof(message));
        
        if (string.IsNullOrWhiteSpace(recipient))
            throw new ArgumentException("Recipient is required", nameof(recipient));
        
        // Clean normalization
        var normalizedType = notificationType.ToLower().Trim();
        
        // Clean settings check
        if (!_notificationSettings.ContainsKey(normalizedType))
            throw new InvalidOperationException($"Notification type '{notificationType}' is not supported");
        
        if (!_notificationSettings[normalizedType])
        {
            await LogNotificationSkippedAsync(normalizedType, message, recipient);
            return;
        }
        
        // Clean but violates OCP - adding new types requires modifying this method
        switch (normalizedType)
        {
            case "email":
                await SendEmailNotificationAsync(message, recipient);
                break;
            case "sms":
                await SendSmsNotificationAsync(message, recipient);
                break;
            case "push":
                await SendPushNotificationAsync(message, recipient);
                break;
            default:
                throw new InvalidOperationException($"Notification type '{notificationType}' is not implemented");
        }
    }
    
    /// <summary>
    /// Sends an email notification with clean implementation
    /// </summary>
    private async Task SendEmailNotificationAsync(string message, string recipient)
    {
        // Clean email validation
        if (!IsValidEmail(recipient))
            throw new ArgumentException("Invalid email address", nameof(recipient));
        
        // Clean email sending logic
        Console.WriteLine($"📧 EMAIL sent to {recipient}:");
        Console.WriteLine($"   Subject: E-commerce Notification");
        Console.WriteLine($"   Message: {message}");
        Console.WriteLine($"   Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        
        // Simulate async email sending
        await Task.Delay(100);
        
        // Clean logging
        await LogNotificationSentAsync("email", message, recipient);
    }
    
    /// <summary>
    /// Sends an SMS notification with clean implementation
    /// </summary>
    private async Task SendSmsNotificationAsync(string message, string recipient)
    {
        // Clean phone validation
        if (!IsValidPhoneNumber(recipient))
            throw new ArgumentException("Invalid phone number", nameof(recipient));
        
        // Clean SMS sending logic
        Console.WriteLine($"📱 SMS sent to {recipient}:");
        Console.WriteLine($"   Message: {message}");
        Console.WriteLine($"   Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        
        // Simulate async SMS sending
        await Task.Delay(200);
        
        // Clean logging
        await LogNotificationSentAsync("sms", message, recipient);
    }
    
    /// <summary>
    /// Sends a push notification with clean implementation
    /// </summary>
    private async Task SendPushNotificationAsync(string message, string recipient)
    {
        // Clean push notification logic
        Console.WriteLine($"🔔 PUSH NOTIFICATION sent to {recipient}:");
        Console.WriteLine($"   Message: {message}");
        Console.WriteLine($"   Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        
        // Simulate async push sending
        await Task.Delay(50);
        
        // Clean logging
        await LogNotificationSentAsync("push", message, recipient);
    }
    
    // Clean helper methods with proper validation
    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
    
    private bool IsValidPhoneNumber(string phone)
    {
        // Clean phone validation logic
        if (string.IsNullOrWhiteSpace(phone))
            return false;
        
        var cleanPhone = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
        return cleanPhone.Length >= 10 && cleanPhone.All(char.IsDigit);
    }
    
    private async Task LogNotificationSentAsync(string type, string message, string recipient)
    {
        Console.WriteLine($"✅ Notification logged: {type} to {recipient}");
        await Task.Delay(10); // Simulate async logging
    }
    
    private async Task LogNotificationSkippedAsync(string type, string message, string recipient)
    {
        Console.WriteLine($"⏭️ Notification skipped: {type} to {recipient} (disabled)");
        await Task.Delay(10); // Simulate async logging
    }
}
```

**Clean Code Strengths:**
- ✅ Excellent documentation and validation
- ✅ Clean method organization
- ✅ Proper error handling
- ✅ Input validation and sanitization
- ✅ Async/await best practices
- ✅ Clear logging and debugging

**SOLID Violations:**
- ❌ **OCP Violation**: Adding new notification types requires modifying the switch statement
- ❌ **Hard to extend**: New notification types need code changes
- ❌ **Testing difficulties**: Hard to test individual notification types
- ❌ **Tight coupling**: All notification logic in one place

## Limitations of Clean Code Without SOLID

### 1. Maintenance Challenges
Despite clean code, this version still has maintenance issues:
- **Ripple effects**: Adding customer features requires changing product service
- **Testing complexity**: Large services are harder to test thoroughly
- **Code duplication**: Similar validation logic repeated across methods

### 2. Extensibility Problems
- **Adding new notification types**: Requires modifying existing switch statements
- **New business rules**: Must be added to already large services
- **Integration difficulties**: Tight coupling makes integration harder

### 3. Scalability Issues
- **Team collaboration**: Multiple developers working on same large files
- **Performance**: Loading unnecessary dependencies for simple operations
- **Deployment**: Changes to one feature affect entire service

## Teaching Value

This version is perfect for demonstrating:

### For Videos 10-14 (SOLID Principles Introduction)
- Show how clean code **is not enough**
- Demonstrate the **limitations** of well-written but poorly architected code
- Highlight the **problems** that SOLID principles solve

### For Videos 04-09 (Refactoring Context)
- Use as an **intermediate step** in refactoring journey
- Show how to **identify architectural problems** in clean code
- Demonstrate **when to apply** architectural principles

### For Videos 01-03 (Clean Code Value)
- Show the **positive aspects** of clean code practices
- Demonstrate **proper formatting, naming, and documentation**
- Highlight the **foundation** that clean code provides

## Related Branches

This clean code version is part of a progressive evolution:
- **Previous Step**: `branch-web-bad-code` (Intentionally bad code)
- **Current Branch**: `branch-web-no-solid` (Clean code without SOLID)
- **Next Step**: `branch-web-no-ds` (SOLID without design patterns)
- **Complete**: `main` (Full clean architecture)

## Key Teaching Points

### 1. Clean Code is the Foundation
- This version shows that clean code practices are **essential**
- Proper naming, formatting, and validation are **non-negotiable**
- Documentation and error handling are **professional requirements**

### 2. Architecture Matters
- Clean code alone **doesn't solve** architectural problems
- Well-written code can still be **difficult to maintain and extend**
- **Structural principles** are needed for scalable software

### 3. Progressive Improvement
- This version represents **significant progress** from bad code
- It's a **necessary step** in the evolution toward good architecture
- Shows that improvement is **incremental and achievable**

## Conclusion

This version demonstrates that:
- **Clean code practices are valuable** and should be maintained
- **Architectural principles are necessary** for maintainable software
- **Good intentions aren't enough** - systematic approaches are needed
- **Evolution is possible** - from bad to clean to architected code

The clean but non-SOLID implementation provides a perfect teaching tool for showing **why architectural principles matter** and **how they solve real problems** that clean code alone cannot address.