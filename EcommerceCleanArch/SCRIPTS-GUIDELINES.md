# SCRIPTS-GUIDELINES: E-commerce Clean Architecture Teaching Examples

## Overview

This document provides concrete code examples and comparisons from the four project versions to support video script creation for the Alura C# clean code course. Each section includes before/after code examples that demonstrate specific concepts in action.

## Project Evolution Overview

The project demonstrates a progressive evolution through four distinct versions:

1. **EcommerceCleanArch-branch-web-bad-code** (branch-web-bad-code) - Intentionally bad practices showing code smells and violations
2. **EcommerceCleanArch-branch-web-no-solid** (branch-web-no-solid) - Clean code without architectural principles  
3. **EcommerceCleanArch-branch-web-no-ds** (branch-web-no-ds) - Clean code + SOLID principles without complex design patterns
4. **EcommerceCleanArch** (main) - Complete clean architecture with all best practices

## Related Documentation

Each project version has its own detailed SCRIPTS-GUIDELINES.md file with specific examples:

- **[Bad Code Examples](../EcommerceCleanArch-branch-web-bad-code/SCRIPTS-GUIDELINES.md)** - Demonstrates code smells, anti-patterns, and violations
- **[Clean Code Without SOLID](../EcommerceCleanArch-branch-web-no-solid/SCRIPTS-GUIDELINES.md)** - Shows clean code limitations without architecture
- **[SOLID Without Design Patterns](../EcommerceCleanArch-branch-web-no-ds/SCRIPTS-GUIDELINES.md)** - Demonstrates SOLID principles with simple implementations
- **[Complete Clean Architecture](./SCRIPTS-GUIDELINES.md)** - This document with full pattern implementations

---

## 1. CLEAN CODE PRINCIPLES

### 1.1 Meaningful Names and Proper Formatting

#### ❌ BAD CODE: Product.cs (web-bad-code version)
```csharp
// produto da loja  
public class Produto
{
public Guid Id{get;set;}=Guid.NewGuid();           // Poor formatting
public string Nome{get;set;}                        // Public setters
public string Descricao{get;set;}
public string x1; // flag temporaria                // Meaningless names
public int temp_val = 0;                           // Temporary variables

public Produto(string n,string d,Dinheiro p,int q,string c){Nome=n;Descricao=d;Preco=p;QuantidadeEstoque=q;Categoria=c;}  // Poor formatting

public void DoSomething(){temp_val++;x1="test";}   // Meaningless method
}
```

#### ✅ GOOD CODE: Product.cs (clean version)
```csharp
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

    public Produto(string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome não pode ser nulo ou vazio", nameof(nome));
        
        Nome = nome;
        Descricao = descricao;
        Preco = preco;
        QuantidadeEstoque = quantidadeEstoque;
        Categoria = categoria;
    }

    public void AtualizarPreco(Dinheiro novoPreco) => 
        Preco = novoPreco ?? throw new ArgumentNullException(nameof(novoPreco));
}
```

**Key Improvements:**
- Proper spacing and formatting
- Meaningful variable names (`Nome` vs `n`, `QuantidadeEstoque` vs `q`)
- Eliminated temporary fields (`x1`, `temp_val`)
- Private setters for encapsulation
- Input validation with meaningful error messages
- Removed meaningless methods

### 1.2 Encapsulation and Validation

#### ❌ BAD CODE: No validation, public setters everywhere
```csharp
public string Nome{get;set;}                    // Anyone can set invalid values
public void AtualizarPreco(Dinheiro np){Preco=np;}  // No null checks
```

#### ✅ GOOD CODE: Proper encapsulation with validation
```csharp
public string Nome { get; private set; }       // Controlled access

public void AtualizarPreco(Dinheiro novoPreco) => 
    Preco = novoPreco ?? throw new ArgumentNullException(nameof(novoPreco));

public void AtualizarEstoque(int quantidade) => 
    QuantidadeEstoque = quantidade >= 0 ? quantidade : 
        throw new ArgumentException("Quantidade do estoque não pode ser negativa", nameof(quantidade));
```

---

## 2. SOLID PRINCIPLES VIOLATIONS AND FIXES

### 2.1 Single Responsibility Principle (SRP)

#### ❌ VIOLATION: EcommerceMegaService.cs (567 lines doing everything)
```csharp
public class EcommerceMegaService : IServicoProduto, IServicoPedido
{
    // Mixed responsibilities: products, orders, customers, notifications, logging, caching
    public static int globalCounter = 0;
    public string tempData = "";
    public Dictionary<string, object> cache = new();
    public List<string> operationHistory = new();

    public async Task<Produto?> ObterProdutoPorIdAsync(Guid id)
    {
        LogOperation($"Getting product {id}");          // Logging responsibility
        ValidateRequest();                              // Validation responsibility
        CheckMaintenanceMode();                         // System state responsibility
        
        var cacheKey = $"product_{id}";
        if (cache.ContainsKey(cacheKey))               // Caching responsibility
        {
            tempData = "from cache";
            return (Produto)cache[cacheKey];
        }
        
        var produto = await _repoProduto.ObterPorIdAsync(id);  // Core business logic
        if (produto != null)
        {
            cache[cacheKey] = produto;                         // Caching responsibility
            await SendNotification($"Product {produto.Nome} accessed");  // Notification responsibility
        }
        
        UpdateSystemHealth();                          // Health monitoring responsibility
        return produto;
    }

    // Similar mixed responsibilities in order methods, customer methods, etc.
    // Methods for: logging, caching, validation, health monitoring, notifications...
}
```

#### ✅ FIX: Separate Services with Single Responsibilities
```csharp
// Product Service - Only handles product operations
public class ServicoProduto(IRepositorioProduto repositorioProduto) : IServicoProduto
{
    private readonly IRepositorioProduto _repositorioProduto = repositorioProduto ?? 
        throw new ArgumentNullException(nameof(repositorioProduto));

    public Task<Produto?> ObterProdutoPorIdAsync(Guid id) => 
        _repositorioProduto.ObterPorIdAsync(id);

    public async Task<Produto> CriarProdutoAsync(string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria)
    {
        var produto = new Produto(nome, descricao, preco, quantidadeEstoque, categoria);
        await _repositorioProduto.AdicionarAsync(produto);
        return produto;
    }
}

// Order Service - Only handles order operations  
public class ServicoPedido(IRepositorioPedido repositorioPedido, IRepositorioProduto repositorioProduto) : IServicoPedido
{
    private readonly IRepositorioPedido _repositorioPedido = repositorioPedido ?? 
        throw new ArgumentNullException(nameof(repositorioPedido));
    private readonly IRepositorioProduto _repositorioProduto = repositorioProduto ?? 
        throw new ArgumentNullException(nameof(repositorioProduto));

    // Clean, focused implementation for orders only
}

// Notification Service - Only handles notifications
public class ServicoNotificacao(IServicoNotificacao servicoNotificacao) : IObservadorPedido
{
    // Only notification-related operations
}
```

### 2.2 Dependency Inversion Principle (DIP)

#### ❌ VIOLATION: TightlyCoupledService.cs
```csharp
public class TightlyCoupledService
{
    // Direct dependencies on concrete classes - violates DIP
    private readonly RepositorioProduto _produtoRepo;
    private readonly RepositorioPedido _pedidoRepo;
    private readonly HardcodedNotificationService _emailNotification;
    
    public TightlyCoupledService()
    {
        // Hardcoded instantiation of concrete classes
        _produtoRepo = new RepositorioProduto();
        _pedidoRepo = new RepositorioPedido();
        _emailNotification = new HardcodedNotificationService("email", true);
    }

    public async Task<Produto> CreateAndSaveProduct(string categoria, string nome, string descricao, decimal preco, int estoque)
    {
        // Direct dependency on concrete classes
        var produto = new DirectInstantiationService().CreateProductByCategory(categoria, nome, descricao, preco, estoque);
        await _produtoRepo.AdicionarAsync(produto);  // Concrete dependency
        await _emailNotification.EnviarNotificacao($"Produto criado: {nome}", "admin@ecommerce.com");  // Concrete dependency
        return produto;
    }
}
```

#### ✅ FIX: Dependency Injection with Abstractions
```csharp
public class ServicoProduto(IRepositorioProduto repositorioProduto) : IServicoProduto
{
    // Depend on abstractions, not concretions
    private readonly IRepositorioProduto _repositorioProduto = repositorioProduto ?? 
        throw new ArgumentNullException(nameof(repositorioProduto));

    public async Task<Produto> CriarProdutoAsync(string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria)
    {
        var produto = new Produto(nome, descricao, preco, quantidadeEstoque, categoria);
        await _repositorioProduto.AdicionarAsync(produto);  // Use abstraction
        return produto;
    }
}

// Dependency injection configuration
services.AddScoped<IRepositorioProduto, RepositorioProduto>();
services.AddScoped<IServicoProduto, ServicoProduto>();
```

### 2.3 Open/Closed Principle (OCP)

#### ❌ VIOLATION: HardcodedNotificationService.cs
```csharp
public class HardcodedNotificationService : IServicoNotificacao
{
    public async Task EnviarNotificacao(string mensagem, string destinatario)
    {
        // Hardcoded logic - violates OCP (requires modification for new types)
        if (_tipoNotificacao.ToLower() == "email")
        {
            Console.WriteLine($"EMAIL enviado para {destinatario}: {mensagem}");
        }
        else if (_tipoNotificacao.ToLower() == "sms")
        {
            Console.WriteLine($"SMS enviado para {destinatario}: {mensagem}");
        }
        else if (_tipoNotificacao.ToLower() == "push")
        {
            Console.WriteLine($"PUSH NOTIFICATION enviado para {destinatario}: {mensagem}");
        }
        // Adding new notification types requires modifying this method!
    }
}
```

#### ✅ FIX: Strategy Pattern (Open for extension, closed for modification)
```csharp
// Base interface - closed for modification
public interface IServicoNotificacao
{
    Task EnviarNotificacao(string mensagem, string destinatario);
}

// Email implementation - open for extension
public class ServicoNotificacaoEmail : IServicoNotificacao
{
    public async Task EnviarNotificacao(string mensagem, string destinatario)
    {
        await Task.Delay(100);
        Console.WriteLine($"EMAIL enviado para {destinatario}: {mensagem}");
    }
}

// SMS implementation - open for extension
public class ServicoNotificacaoSms : IServicoNotificacao
{
    public async Task EnviarNotificacao(string mensagem, string destinatario)
    {
        await Task.Delay(100);
        Console.WriteLine($"SMS enviado para {destinatario}: {mensagem}");
    }
}

// Strategy pattern for managing different types
public class EstrategiaNotificacao
{
    private readonly Dictionary<string, IServicoNotificacao> _estrategias = new()
    {
        { "email", new ServicoNotificacaoEmail() },
        { "sms", new ServicoNotificacaoSms() }
        // Easy to add new types without modifying existing code
    };

    public async Task EnviarNotificacao(string tipo, string mensagem, string destinatario)
    {
        if (_estrategias.TryGetValue(tipo.ToLower(), out var servico))
        {
            await servico.EnviarNotificacao(mensagem, destinatario);
        }
        else
        {
            throw new InvalidOperationException($"Tipo de notificação '{tipo}' não suportado");
        }
    }
}
```

---

## 3. DESIGN PATTERNS IMPLEMENTATIONS

### 3.1 Factory Pattern

#### ❌ PROBLEM: DirectInstantiationService.cs (Scattered creation logic)
```csharp
public class DirectInstantiationService
{
    // Scattered creation logic with duplicated validation
    public Produto CreateElectronicsProduct(string nome, string descricao, decimal preco, int estoque)
    {
        if (string.IsNullOrEmpty(nome))
            throw new ArgumentException("Electronics product name cannot be empty");
        if (preco < 10)
            throw new ArgumentException("Electronics products must cost at least $10");
        
        var produto = new Produto(nome, descricao, new Dinheiro(preco), estoque, "Eletrônicos");
        
        // Electronics-specific logic scattered here
        if (nome.ToLower().Contains("smartphone") || nome.ToLower().Contains("laptop"))
        {
            Console.WriteLine($"High-tech electronics product created: {nome}");
        }
        return produto;
    }

    public Produto CreateClothingProduct(string nome, string descricao, decimal preco, int estoque)
    {
        // Different validation rules hardcoded in each method
        if (string.IsNullOrEmpty(nome))
            throw new ArgumentException("Clothing product name cannot be empty");
        if (preco < 5)
            throw new ArgumentException("Clothing products must cost at least $5");
        
        var produto = new Produto(nome, descricao, new Dinheiro(preco), estoque, "Roupas");
        return produto;
    }

    // Giant if/else chain instead of factory pattern
    public Produto CreateProductByCategory(string categoria, string nome, string descricao, decimal preco, int estoque)
    {
        if (categoria.ToLower() == "eletronicos" || categoria.ToLower() == "eletrônicos")
            return CreateElectronicsProduct(nome, descricao, preco, estoque);
        else if (categoria.ToLower() == "roupas" || categoria.ToLower() == "vestuario")
            return CreateClothingProduct(nome, descricao, preco, estoque);
        // ... more hardcoded conditions
    }
}
```

#### ✅ SOLUTION: Clean Factory Pattern
```csharp
public static class FabricaProduto
{
    public static Produto CriarProdutoEletronico(string nome, string descricao, decimal preco, int quantidadeEstoque) =>
        new(nome, descricao, new Dinheiro(preco), quantidadeEstoque, "Eletrônicos");

    public static Produto CriarProdutoRoupa(string nome, string descricao, decimal preco, int quantidadeEstoque) =>
        new(nome, descricao, new Dinheiro(preco), quantidadeEstoque, "Roupas");

    public static Produto CriarProdutoLivro(string nome, string descricao, decimal preco, int quantidadeEstoque) =>
        new(nome, descricao, new Dinheiro(preco), quantidadeEstoque, "Livros");

    public static Produto CriarProduto(string categoria, string nome, string descricao, decimal preco, int quantidadeEstoque) =>
        categoria.ToLower() switch
        {
            "eletronicos" or "eletrônicos" => CriarProdutoEletronico(nome, descricao, preco, quantidadeEstoque),
            "roupas" or "vestuario" or "vestuário" => CriarProdutoRoupa(nome, descricao, preco, quantidadeEstoque),
            "livros" => CriarProdutoLivro(nome, descricao, preco, quantidadeEstoque),
            _ => new Produto(nome, descricao, new Dinheiro(preco), quantidadeEstoque, categoria)
        };
}
```

**Benefits:**
- Centralized creation logic
- Modern C# switch expressions
- Easy to extend for new product types
- Consistent validation and formatting

### 3.2 Observer Pattern

#### ❌ PROBLEM: Direct coupling in order creation
```csharp
// In bad code version - direct notification calls
public async Task<Pedido> CriarPedidoAsync(Guid clienteId, List<Guid> produtoIds)
{
    // ... order creation logic
    
    // Direct coupling to notification service
    await _notificationService.EnviarNotificacao($"Order {order.Id} created", customer.Email.Valor);
    
    // What if we need to add more notifications? Email, SMS, logging, analytics?
    // We'd have to modify this method every time
    
    return order;
}
```

#### ✅ SOLUTION: Observer Pattern for Notifications
```csharp
// Observer interface
public interface IObservadorPedido
{
    Task AoPedidoCriado(Guid pedidoId, Guid clienteId);
}

// Notification observer
public class ObservadorNotificacaoPedido(IServicoNotificacao servicoNotificacao, IRepositorioCliente repositorioCliente) : IObservadorPedido
{
    private readonly IServicoNotificacao _servicoNotificacao = servicoNotificacao ?? 
        throw new ArgumentNullException(nameof(servicoNotificacao));
    private readonly IRepositorioCliente _repositorioCliente = repositorioCliente ?? 
        throw new ArgumentNullException(nameof(repositorioCliente));

    public async Task AoPedidoCriado(Guid pedidoId, Guid clienteId)
    {
        var cliente = await _repositorioCliente.ObterPorIdAsync(clienteId);
        if (cliente != null)
        {
            await _servicoNotificacao.EnviarNotificacao(
                $"Seu pedido {pedidoId} foi criado com sucesso!", 
                cliente.Email.Valor);
        }
    }
}

// Order service with observer pattern
public class ServicoPedido
{
    private readonly List<IObservadorPedido> _observadoresPedido = [];
    
    public void AdicionarObservador(IObservadorPedido observador)
    {
        _observadoresPedido.Add(observador);
    }

    public async Task<Pedido> CriarPedidoAsync(Guid clienteId, List<Guid> produtoIds)
    {
        // ... order creation logic
        
        // Notify all observers - decoupled and extensible
        foreach (var observador in _observadoresPedido)
        {
            await observador.AoPedidoCriado(pedido.Id, clienteId);
        }
        
        return pedido;
    }
}
```

**Benefits:**
- Loose coupling between order creation and notifications
- Easy to add new observers (logging, analytics, etc.)
- Order service doesn't need to change when adding new notifications
- Follows Single Responsibility Principle

---

## 4. PROGRESSIVE ARCHITECTURE EVOLUTION

### Version Comparison Summary

| Aspect | Bad Code | No SOLID | No Design Patterns | Clean Architecture |
|--------|----------|----------|-------------------|-------------------|
| **Line Count** | EcommerceMegaService: 567 lines | Clean but coupled | SOLID compliant | Optimal separation |
| **Responsibilities** | All mixed in mega classes | Cleaner but not separated | Properly separated | Single responsibility |
| **Dependencies** | Hardcoded instantiation | Clean code, tight coupling | Dependency injection | Full DI with abstractions |
| **Extensibility** | Requires modification | Limited extensibility | Extensible via inheritance | Extensible via composition |
| **Testability** | Very difficult to test | Somewhat testable | Easily testable | Fully unit testable |

### Key Metrics Improvement

- **Code Complexity**: From 567-line mega class to focused 30-50 line services
- **Coupling**: From tight coupling to loose coupling via interfaces
- **Testability**: From untestable to fully unit testable with mocks
- **Maintainability**: From rigid to flexible and extensible

---

## 5. VIDEO SCRIPT USAGE GUIDELINES

### 5.1 For Clean Code Videos (01-03)

**Key Examples to Use:**
- Product.cs comparison showing formatting, naming, and encapsulation
- Before/after constructor validation
- Public setters vs private setters with controlled methods

**Script Points:**
- "Look at how the same class transforms from unreadable to professional"
- "Notice how meaningful names make the code self-documenting"
- "See how proper encapsulation protects our business rules"

### 5.2 For SOLID Principle Videos (10-14)

**Key Examples to Use:**
- EcommerceMegaService.cs vs separated services for SRP
- TightlyCoupledService.cs vs dependency injection for DIP
- HardcodedNotificationService.cs vs Strategy pattern for OCP

**Script Points:**
- "This 567-line class violates every SOLID principle"
- "Watch how dependency injection transforms tight coupling"
- "See how Strategy pattern makes code open for extension"

### 5.3 For Design Pattern Videos (15-19)

**Key Examples to Use:**
- DirectInstantiationService.cs vs Factory pattern
- Direct notification calls vs Observer pattern
- Hardcoded if/else vs Strategy pattern

**Script Points:**
- "Patterns solve real problems, not just academic exercises"
- "See how Factory pattern centralizes creation logic"
- "Observer pattern makes our system extensible without modification"

### 5.4 For Refactoring Videos (04-09)

**Key Examples to Use:**
- Show progressive transformation through all four versions
- Demonstrate how each step improves specific aspects
- Highlight measurable improvements (line count, complexity)

**Script Points:**
- "Refactoring is a journey, not a destination"
- "Each step provides immediate value"
- "Notice how we can measure the improvements"

---

## 6. CROSS-PROJECT TEACHING STRATEGIES

### 6.1 Progressive Teaching Approach

**Phase 1: Problem Identification (Bad Code)**
- Start with `EcommerceCleanArch-branch-web-bad-code` (branch-web-bad-code) to show **what not to do**
- Identify specific pain points and code smells
- Create motivation for improvement

**Phase 2: Basic Improvement (Clean Code)**
- Move to `EcommerceCleanArch-branch-web-no-solid` (branch-web-no-solid) to show **clean code benefits**
- Demonstrate formatting, naming, and basic structure improvements
- Show limitations of clean code without architecture

**Phase 3: Architectural Improvement (SOLID)**
- Progress to `EcommerceCleanArch-branch-web-no-ds` (branch-web-no-ds) to show **SOLID principles**
- Demonstrate proper separation of concerns
- Show benefits of testable, maintainable architecture

**Phase 4: Pattern Implementation (Complete)**
- Finish with `EcommerceCleanArch` (main) to show **design patterns**
- Demonstrate when and why patterns add value
- Show complete professional implementation

### 6.2 Video Script Cross-References

**Videos 01-03 (Clean Code):**
- **Start**: Bad code examples from `EcommerceCleanArch-branch-web-bad-code/SCRIPTS-GUIDELINES.md`
- **Progress**: Clean improvements from `EcommerceCleanArch-branch-web-no-solid/SCRIPTS-GUIDELINES.md`
- **End**: Foundation concepts from this document

**Videos 04-09 (Refactoring):**
- **Show**: Progressive evolution across all four versions
- **Demonstrate**: Step-by-step improvements
- **Measure**: Concrete metrics and benefits

**Videos 10-14 (SOLID Principles):**
- **Start**: Clean but non-SOLID from `EcommerceCleanArch-branch-web-no-solid/SCRIPTS-GUIDELINES.md`
- **Progress**: SOLID implementation from `EcommerceCleanArch-branch-web-no-ds/SCRIPTS-GUIDELINES.md`
- **End**: Complete SOLID with patterns from this document

**Videos 15-19 (Design Patterns):**
- **Start**: Simple implementations from `EcommerceCleanArch-branch-web-no-ds/SCRIPTS-GUIDELINES.md`
- **Progress**: Pattern implementations from this document
- **End**: When to use patterns vs simple solutions

**Videos 20-22 (Pragmatism):**
- **Compare**: All four versions to show trade-offs
- **Discuss**: When each approach is appropriate
- **Balance**: Complexity vs simplicity decisions

## 7. CONCLUSION

This comprehensive documentation system provides:

1. **Four Complete Teaching Examples** - Each version demonstrates specific concepts
2. **Progressive Complexity** - Students can follow the evolution step by step
3. **Concrete Code Examples** - Real, executable code for every concept
4. **Cross-References** - Easy navigation between related concepts
5. **Teaching Strategies** - Specific guidance for video script creation

The multi-project approach allows instructors to:
- **Demonstrate evolution** rather than just showing final results
- **Motivate improvements** by showing real problems first
- **Build understanding incrementally** with each version
- **Provide context** for why each principle and pattern matters

**Key Teaching Principles:**
1. **Show, don't just tell** - Use real code examples from all versions
2. **Progressive complexity** - Build understanding step by step across projects
3. **Measurable improvements** - Demonstrate concrete benefits of each evolution
4. **Real-world context** - Use meaningful business domain examples consistently
5. **Cross-project continuity** - Maintain consistent domain and examples across all versions