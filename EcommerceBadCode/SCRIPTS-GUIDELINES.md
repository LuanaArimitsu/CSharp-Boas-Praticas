# SCRIPTS-GUIDELINES: Exemplos de Código Ruim

## Visão Geral

Esta é a **versão de código intencionalmente ruim** (branch-web-bad-code) do projeto E-commerce Clean Architecture. Esta versão demonstra code smells comuns, anti-padrões e violações dos princípios de código limpo que os desenvolvedores devem evitar.

## Propósito

Esta versão serve como o exemplo **"antes"** em materiais de ensino, mostrando:
- Code smells e anti-padrões
- Violações dos princípios SOLID
- Decisões de arquitetura ruins
- Pesadelos de manutenção
- Dificuldades de teste

## Key Bad Practices Demonstrated

### 1. MASSIVE GOD CLASSES

#### EcommerceMegaService.cs (567 lines)
```csharp
public class EcommerceMegaService : IServicoProduto, IServicoPedido
{
    // ALL RESPONSIBILITIES MIXED TOGETHER:
    // - Product management
    // - Order management  
    // - Customer management
    // - Notifications
    // - Logging
    // - Caching
    // - System health monitoring
    // - Global state management
    
    public static int globalCounter = 0;           // Global state
    public string tempData = "";                   // Temporary variables
    public Dictionary<string, object> cache = new(); // Manual caching
    public List<string> operationHistory = new();   // Manual logging
    
    public EcommerceMegaService(...)
    {
        // Constructor doing too much work
        _repoProduto = repoProduto;
        _repoPedido = repoPedido;
        _repoCliente = repoCliente;
        _notificacao = notificacao;
        
        globalCounter++;                    // Side effects in constructor
        LogOperation("MegaService initialized");
        ValidateSystemHealth();
        InitializeCache();
    }
    
    // 567 lines of mixed responsibilities follow...
}
```

**Problems Demonstrated:**
- ❌ Single Responsibility Principle violation (does everything)
- ❌ Global state management
- ❌ Constructor with side effects
- ❌ Impossible to unit test
- ❌ Tight coupling to everything
- ❌ Maintenance nightmare

### 2. TIGHT COUPLING

#### TightlyCoupledService.cs
```csharp
public class TightlyCoupledService
{
    // Direct dependencies on concrete classes
    private readonly RepositorioProduto _produtoRepo;
    private readonly HardcodedNotificationService _emailNotification;
    private readonly DirectInstantiationService _instantiationService;
    
    public TightlyCoupledService()
    {
        // Hardcoded instantiation - violates Dependency Inversion
        _produtoRepo = new RepositorioProduto();
        _emailNotification = new HardcodedNotificationService("email", true);
        _instantiationService = new DirectInstantiationService();
    }
    
    public async Task<Produto> CreateAndSaveProduct(string categoria, string nome, string descricao, decimal preco, int estoque)
    {
        // Tight coupling to concrete implementations
        var produto = _instantiationService.CreateProductByCategory(categoria, nome, descricao, preco, estoque);
        await _produtoRepo.AdicionarAsync(produto);
        await _emailNotification.EnviarNotificacao($"Produto criado: {nome}", "admin@ecommerce.com");
        
        // Hardcoded logging
        Console.WriteLine($"Product {nome} created and saved to concrete repository");
        
        return produto;
    }
}
```

**Problems Demonstrated:**
- ❌ Dependency Inversion Principle violation
- ❌ Hardcoded dependencies
- ❌ Impossible to mock for testing
- ❌ Changes in dependencies break this class
- ❌ Inflexible and non-extensible

### 3. POOR ENTITY DESIGN

#### Product.cs
```csharp
// produto da loja
public class Produto
{
    // Public setters everywhere - no encapsulation
    public Guid Id{get;set;}=Guid.NewGuid();
    public string Nome{get;set;}
    public string Descricao{get;set;}
    public Dinheiro Preco{get;set;}
    public int QuantidadeEstoque{get;set;}
    public string Categoria{get;set;}
    public DateTime CriadoEm{get;set;}=DateTime.UtcNow;
    public bool EstaAtivo{get;set;}=true;
    
    // Meaningless temporary fields
    public string x1; // flag temporaria
    public int temp_val = 0;
    
    // Poor formatting, meaningless parameter names
    public Produto(string n,string d,Dinheiro p,int q,string c){Nome=n;Descricao=d;Preco=p;QuantidadeEstoque=q;Categoria=c;}
    
    // No validation, poor formatting
    public void AtualizarPreco(Dinheiro np){Preco=np;}
    public void AtualizarEstoque(int q){QuantidadeEstoque=q;}
    public void Desativar(){EstaAtivo=false;}
    public void Ativar(){EstaAtivo=true;}
    public bool EstaDisponivel(int qs){return EstaAtivo&&QuantidadeEstoque>=qs;}
    
    // Meaningless method
    public void DoSomething(){temp_val++;x1="test";}
}
```

**Problems Demonstrated:**
- ❌ No encapsulation (public setters)
- ❌ No input validation
- ❌ Poor formatting and spacing
- ❌ Meaningless variable names (`n`, `d`, `p`, `q`, `c`)
- ❌ Temporary fields that don't belong
- ❌ Meaningless methods
- ❌ No defensive programming

### 4. HARDCODED IMPLEMENTATIONS

#### HardcodedNotificationService.cs
```csharp
public class HardcodedNotificationService : IServicoNotificacao
{
    private readonly string _tipoNotificacao;
    private readonly bool _isEnabled;
    
    public HardcodedNotificationService(string tipoNotificacao, bool isEnabled)
    {
        _tipoNotificacao = tipoNotificacao;
        _isEnabled = isEnabled;
    }
    
    public async Task EnviarNotificacao(string mensagem, string destinatario)
    {
        // Massive if/else chain - violates Open/Closed Principle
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
        else if (_tipoNotificacao.ToLower() == "whatsapp")
        {
            Console.WriteLine($"WHATSAPP enviado para {destinatario}: {mensagem}");
        }
        else if (_tipoNotificacao.ToLower() == "telegram")
        {
            Console.WriteLine($"TELEGRAM enviado para {destinatario}: {mensagem}");
        }
        else if (_tipoNotificacao.ToLower() == "slack")
        {
            Console.WriteLine($"SLACK enviado para {destinatario}: {mensagem}");
        }
        else if (_tipoNotificacao.ToLower() == "discord")
        {
            Console.WriteLine($"DISCORD enviado para {destinatario}: {mensagem}");
        }
        else if (_tipoNotificacao.ToLower() == "teams")
        {
            Console.WriteLine($"TEAMS enviado para {destinatario}: {mensagem}");
        }
        // ... more hardcoded types
        else
        {
            Console.WriteLine($"NOTIFICATION TYPE NOT SUPPORTED: {_tipoNotificacao}");
        }
    }
}
```

**Problems Demonstrated:**
- ❌ Open/Closed Principle violation
- ❌ Giant if/else chain
- ❌ Adding new types requires modifying existing code
- ❌ Difficult to test each notification type
- ❌ Code duplication
- ❌ No extensibility

### 5. SCATTERED OBJECT CREATION

#### DirectInstantiationService.cs
```csharp
public class DirectInstantiationService
{
    // Scattered creation logic with duplicated validation
    public Produto CreateElectronicsProduct(string nome, string descricao, decimal preco, int estoque)
    {
        // Duplicated validation logic
        if (string.IsNullOrEmpty(nome))
            throw new ArgumentException("Electronics product name cannot be empty");
        if (preco < 10)
            throw new ArgumentException("Electronics products must cost at least $10");
        
        var produto = new Produto(nome, descricao, new Dinheiro(preco), estoque, "Eletrônicos");
        
        // Business logic scattered in creation method
        if (nome.ToLower().Contains("smartphone") || nome.ToLower().Contains("laptop"))
        {
            Console.WriteLine($"High-tech electronics product created: {nome}");
        }
        return produto;
    }
    
    public Produto CreateClothingProduct(string nome, string descricao, decimal preco, int estoque)
    {
        // Different validation rules in each method
        if (string.IsNullOrEmpty(nome))
            throw new ArgumentException("Clothing product name cannot be empty");
        if (preco < 5)
            throw new ArgumentException("Clothing products must cost at least $5");
        
        var produto = new Produto(nome, descricao, new Dinheiro(preco), estoque, "Roupas");
        
        // More scattered business logic
        if (nome.ToLower().Contains("shirt") || nome.ToLower().Contains("pants"))
        {
            Console.WriteLine($"Basic clothing item created: {nome}");
        }
        return produto;
    }
    
    // Giant method with if/else chain
    public Produto CreateProductByCategory(string categoria, string nome, string descricao, decimal preco, int estoque)
    {
        // Hardcoded category logic
        if (categoria.ToLower() == "eletronicos" || categoria.ToLower() == "eletrônicos")
            return CreateElectronicsProduct(nome, descricao, preco, estoque);
        else if (categoria.ToLower() == "roupas" || categoria.ToLower() == "vestuario")
            return CreateClothingProduct(nome, descricao, preco, estoque);
        else if (categoria.ToLower() == "livros" || categoria.ToLower() == "books")
            return CreateBookProduct(nome, descricao, preco, estoque);
        else if (categoria.ToLower() == "casa" || categoria.ToLower() == "home")
            return CreateHomeProduct(nome, descricao, preco, estoque);
        else
            throw new ArgumentException($"Categoria não suportada: {categoria}");
    }
}
```

**Problems Demonstrated:**
- ❌ Scattered and duplicated validation logic
- ❌ Business logic mixed with creation logic
- ❌ Giant if/else chains
- ❌ Difficult to extend for new product types
- ❌ Code duplication
- ❌ Inconsistent validation rules

## Code Smell Examples

### 1. Long Method (EcommerceMegaService methods)
- Methods with 50+ lines
- Mixed responsibilities
- Difficult to understand and maintain

### 2. Large Class (EcommerceMegaService)
- 567 lines in a single class
- Multiple reasons to change
- Impossible to test effectively

### 3. Primitive Obsession
- Using strings for everything instead of value objects
- No type safety
- No validation at the type level

### 4. Data Class (Bad Product entity)
- Just getters and setters
- No behavior
- No encapsulation

### 5. Shotgun Surgery
- Changes require modifications in multiple places
- Adding new notification types requires changing multiple methods
- No centralized logic

## Anti-Patterns Demonstrated

### 1. God Object
- `EcommerceMegaService` knows about everything
- Violates Single Responsibility Principle
- Impossible to test or maintain

### 2. Hardcoded Dependencies
- `TightlyCoupledService` creates its own dependencies
- Cannot be mocked or tested
- Inflexible and brittle

### 3. Magic Numbers and Strings
- Hardcoded values throughout the code
- No constants or configuration
- Difficult to change behavior

### 4. Leaky Abstractions
- Implementation details exposed
- Poor encapsulation
- Tight coupling between layers

## Testing Difficulties

This version demonstrates why bad code is difficult to test:

1. **God Classes**: Too many responsibilities to test effectively
2. **Tight Coupling**: Cannot mock dependencies
3. **Hardcoded Values**: Cannot test different scenarios
4. **Side Effects**: Methods have unpredictable behavior
5. **Global State**: Tests interfere with each other

## Maintenance Problems

This version shows common maintenance issues:

1. **Ripple Effects**: Small changes break multiple parts
2. **Code Duplication**: Same logic in multiple places
3. **Inconsistent Behavior**: Different validation rules everywhere
4. **Poor Documentation**: Code doesn't explain itself
5. **Technical Debt**: Shortcuts that make future changes harder

## Usage in Teaching

This version is perfect for demonstrating:

### For Videos 01-03 (Clean Code Basics)
- Show the `Product.cs` entity with all its problems
- Demonstrate poor formatting, naming, and structure
- Highlight the lack of encapsulation and validation

### For Videos 04-09 (Refactoring) - **WEB PROJECT USAGE**
- **Start the web application**: `dotnet run --urls "http://localhost:5218"`
- **Navigate to Products page**: `/produtos` to show god class in action
- **Navigate to Clients page**: `/clientes` to show inconsistent architecture
- **Demonstrate visual problems**: Show how god class affects user experience

#### Video 04 Script - Complete Web Demo:

**📹 RECORDING SETUP:**
```bash
# Terminal commands for video recording
cd /path/to/EcommerceBadCode/src/EcommerceCleanArch.Web
dotnet run --urls "http://localhost:5218"
# Open browser at http://localhost:5218
# Open browser developer tools (F12) to show console
```

**🎬 DEMO SEQUENCE:**

1. **Introduction (30 seconds)**:
   ```text
   "Today we'll see how a God Class affects real users through a web interface. 
   This isn't just theoretical - you'll see the actual performance and maintenance problems."
   ```

2. **Show the Web Application (1 minute)**:
   - Navigate to `http://localhost:5218`
   - Show the main interface
   - Point out: "This looks normal, but let's see what happens behind the scenes"
   - Open browser Developer Tools → Console tab

3. **Navigate to Products Page (2 minutes)**:
   - Click "Produtos" menu item → `http://localhost:5218/produtos`
   - Show the products list interface
   - Point out: "Let's create a simple product and watch what happens"

4. **Demonstrate God Class in Action (3-4 minutes)**:
   - Click "Novo Produto" button
   - Fill out the form:
     ```
     Nome: iPhone 15
     Descrição: Latest Apple smartphone
     Categoria: Eletrônicos
     Preço: 5999.99
     Estoque: 10
     ```
   - **Before clicking save**: "Watch the console - creating one product shouldn't trigger all this"
   - Click "Criar Produto"
   - **Show console output**: Point out all the mixed responsibilities:
     ```
     🔄 MegaService: Carregando todos os produtos...
     📊 Atualizando estatísticas de produtos...
     🔔 NOTIFICAÇÃO: Produto iPhone 15 criado
     📝 LOG: Produto criado - iPhone 15
     ⚡ Verificando regras de negócio...
     💾 Salvando no cache...
     📊 Atualizando estatísticas...
     ```

5. **Show the God Class Code (2-3 minutes)**:
   - Switch to VS Code/editor
   - Open `src/EcommerceCleanArch.Web/Pages/Produtos.razor`
   - Highlight the injection:
     ```csharp
     @inject EcommerceMegaService MegaService  // ❌ God Class!
     ```
   - Show the method call:
     ```csharp
     var produto = await MegaService.CriarProdutoAsync(...);
     ```
   - Open `src/EcommerceCleanArch.App/Application/Services/EcommerceMegaService.cs`
   - Scroll through the **567 lines** of mixed responsibilities
   - Point out: "567 lines! Product + orders + clients + notifications + logging + caching!"

6. **Show Inconsistent Architecture (2 minutes)**:
   - Go back to browser
   - Navigate to `http://localhost:5218/clientes`
   - Click "Novo Cliente"
   - Fill out form and create a client
   - **Point out console differences**: Less logging, different behavior
   - Show in code: `src/EcommerceCleanArch.Web/Pages/Clientes.razor`
   - Highlight comment: `// BAD PRACTICE: Inconsistent dependency injection`
   - Show how it mixes god class with direct repository

7. **Demonstrate Performance Problems (2 minutes)**:
   - Go back to Products page
   - Try to update product stock
   - Show how simple stock update triggers unnecessary operations:
     ```
     ⚡ Atualizando estoque...
     📊 Atualizando estatísticas de estoque...
     🔔 NOTIFICAÇÃO: Estoque atualizado
     📝 LOG: Estoque atualizado
     💾 Cache invalidado...
     ⚖️ Verificando regras de negócio...
     ```
   - Point out: "Just changing a number should not trigger all this!"

8. **Highlight Real-World Problems (1-2 minutes)**:
   - **Poor Performance**: "Every simple action takes longer than needed"
   - **Debugging Nightmare**: "Look at all this unrelated logging for one simple action"
   - **Inconsistent Behavior**: "Some pages are fast, others slow - confusing for users"
   - **Testing Difficulty**: "How do you test this? Mock everything?"
   - **Maintenance Hell**: "Need to change logging? You have to touch the product creation code!"

**💡 KEY POINTS TO EMPHASIZE:**
- This is a **real web application** showing **real problems**
- Users experience **slow performance** because of god class overhead
- Developers face **debugging nightmares** with mixed logging
- **Inconsistent architecture** makes the application unpredictable
- Simple actions become **complex operations** due to mixed responsibilities

**🔚 CONCLUSION:**
```text
"This is why we avoid God Classes. They don't just make code harder to read - 
they make applications slower, debugging harder, and user experience worse. 
In the next videos, we'll refactor this step by step to show you better approaches."
```

### For Videos 10-14 (SOLID Principles) - **WEB PROJECT INTEGRATION**
- **Live demonstration**: Use web interface to show SOLID violations in real-time
- **Interactive examples**: Users can see how violations affect actual functionality
- **Visual feedback**: Browser console shows the chaos of mixed responsibilities

#### Suggested Web Demo Flow:
1. **Single Responsibility Violation**: 
   - Create a product via web form
   - Show console output revealing god class doing product + logging + caching + notifications

2. **Open/Closed Violation**:
   - Attempt to add new notification type
   - Show how it requires modifying existing code in god class

3. **Dependency Inversion Violation**:
   - Show how web pages are tightly coupled to concrete god class
   - Point out injection of `EcommerceMegaService` instead of interfaces

### For Videos 15-19 (Design Patterns) - **WEB VISUAL EXAMPLES**
- **Before patterns**: Use web interface to show hardcoded implementations
- **Pattern problems**: Demonstrate visual pain points users experience
- **Real-world context**: Show how poor patterns affect actual user workflows

## 🎥 Quick Reference for Video Recording

### Essential Commands
```bash
# Start web application
cd src/EcommerceCleanArch.Web
dotnet run --urls "http://localhost:5218"

# Test that it builds first
dotnet build

# If port is busy, try:
dotnet run --urls "http://localhost:5219"
```

### Key URLs for Demo
- **Main application**: `http://localhost:5218`
- **Products page**: `http://localhost:5218/produtos`
- **Clients page**: `http://localhost:5218/clientes`

### Files to Show in Demo
1. **God class injection**: `src/EcommerceCleanArch.Web/Pages/Produtos.razor` (line 8)
2. **God class implementation**: `src/EcommerceCleanArch.App/Application/Services/EcommerceMegaService.cs`
3. **Inconsistent usage**: `src/EcommerceCleanArch.Web/Pages/Clientes.razor` (lines 199-203)
4. **Dependency injection setup**: `src/EcommerceCleanArch.Web/Program.cs` (lines 9-11)

### Expected Console Output Examples
**When creating a product:**
```
🔄 MegaService: Carregando todos os produtos...
⚠️ ALERTA: Produto iPhone 15 com estoque baixo!
📊 Atualizando estatísticas de produtos...
🔔 NOTIFICAÇÃO: Produto iPhone 15 criado
📝 LOG: Produto criado
```

**When creating a client:**
```
⚠️ BAD PRACTICE: Using MegaService inconsistently
⚠️ Falling back to direct repository call for clients
⚠️ BAD PRACTICE: Inconsistent client creation approach
```

### Demo Form Data (Copy-Paste Ready)
**Product Form:**
- Nome: `iPhone 15 Pro`
- Descrição: `Latest Apple smartphone with advanced features`
- Categoria: `Eletrônicos`
- Preço: `5999.99`
- Estoque: `3` (triggers low stock alert)

**Client Form:**
- Nome: `Leonardo Silva`
- Email: `leonardo@exemplo.com`
- Telefone: `(11) 99999-9999`
- Endereço: `Rua da Inovação, 123, São Paulo, SP`

### Browser Setup for Recording
1. Open Developer Tools (F12)
2. Go to Console tab
3. Clear console before demo
4. Resize window for good screen recording
5. Zoom level: 125% for better visibility

## Related Branches

This bad code version is part of a progressive evolution:
- **Current Branch**: `branch-web-bad-code` (Intentionally bad code)
- **Next Step**: `branch-web-no-solid` (Clean code without SOLID)
- **Advanced**: `branch-web-no-ds` (SOLID without design patterns)  
- **Complete**: `main` (Full clean architecture)

## Conclusion

This version serves as a powerful teaching tool by demonstrating:
- **Real-world bad practices** that developers encounter
- **Concrete problems** that arise from poor code quality
- **Measurable pain points** in maintenance and testing
- **Motivation** for learning better practices

The exaggerated bad practices make it clear why clean code principles, SOLID principles, and design patterns are valuable for professional software development.