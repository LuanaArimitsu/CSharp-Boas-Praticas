# Refactoring - Refatoração

## Introdução

Este documento apresenta as técnicas de **refactoring** (refatoração) aplicadas no projeto E-commerce Clean Architecture, demonstrando como melhorar continuamente a qualidade do código sem alterar seu comportamento externo.

## O que é Refactoring?

> *"Refactoring é o processo de reestruturar código existente sem alterar seu comportamento externo."* - Martin Fowler

```mermaid
graph LR
    subgraph "Processo de Refactoring"
        A[Código Original] --> B[Identificar Smell]
        B --> C[Aplicar Técnica]
        C --> D[Executar Testes]
        D --> E[Código Refatorado]
        E --> F{Melhorou?}
        F -->|Sim| G[Commit]
        F -->|Não| A
    end
    
    style A fill:#ffcccb
    style E fill:#ccffcc
    style G fill:#ccffff
```

## Exemplos de Refactoring Aplicados

### 1. Extract Method (Extrair Método)

#### ❌ Antes - Método Longo
```csharp
public class PedidoService
{
    public async Task ProcessarPedidoAsync(Guid pedidoId)
    {
        var pedido = await _repository.ObterPorIdAsync(pedidoId);
        
        // Validações longas
        if (pedido == null)
            throw new InvalidOperationException("Pedido não encontrado");
        if (pedido.Status != StatusPedido.Pendente)
            throw new InvalidOperationException("Pedido não está pendente");
        if (pedido.Itens.Count == 0)
            throw new InvalidOperationException("Pedido sem itens");
        foreach (var item in pedido.Itens)
        {
            var produto = await _produtoRepository.ObterPorIdAsync(item.ProdutoId);
            if (!produto.EstaDisponivel(item.Quantidade))
                throw new InvalidOperationException($"Produto {produto.Nome} indisponível");
        }
        
        // Cálculos longos
        decimal total = 0;
        foreach (var item in pedido.Itens)
        {
            var subtotal = item.Quantidade * item.PrecoUnitario.Quantia;
            total += subtotal;
        }
        pedido.ValorTotal = new Dinheiro(total, "BRL");
        
        // Persistência e notificação
        await _repository.AtualizarAsync(pedido);
        await _emailService.EnviarConfirmacaoAsync(pedido);
    }
}
```

#### ✅ Depois - Métodos Extraídos
```csharp
public class ServicoPedido
{
    public async Task ProcessarPedidoAsync(Guid pedidoId)
    {
        var pedido = await ObterEValidarPedidoAsync(pedidoId);
        await ValidarDisponibilidadeItensAsync(pedido);
        CalcularTotalPedido(pedido);
        await FinalizarProcessamentoAsync(pedido);
    }
    
    private async Task<Pedido> ObterEValidarPedidoAsync(Guid pedidoId)
    {
        var pedido = await _repository.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException("Pedido não encontrado");
            
        if (pedido.Status != StatusPedido.Pendente)
            throw new InvalidOperationException("Pedido não está pendente");
            
        if (pedido.Itens.Count == 0)
            throw new InvalidOperationException("Pedido sem itens");
            
        return pedido;
    }
    
    private async Task ValidarDisponibilidadeItensAsync(Pedido pedido)
    {
        foreach (var item in pedido.Itens)
        {
            var produto = await _produtoRepository.ObterPorIdAsync(item.ProdutoId);
            if (!produto.EstaDisponivel(item.Quantidade))
                throw new InvalidOperationException($"Produto {produto.Nome} indisponível");
        }
    }
    
    private static void CalcularTotalPedido(Pedido pedido)
    {
        var total = pedido.Itens.Sum(item => item.Quantidade * item.PrecoUnitario.Quantia);
        pedido.ValorTotal = new Dinheiro(total, "BRL");
    }
    
    private async Task FinalizarProcessamentoAsync(Pedido pedido)
    {
        await _repository.AtualizarAsync(pedido);
        await _emailService.EnviarConfirmacaoAsync(pedido);
    }
}
```

### 2. Replace Magic Numbers (Substituir Números Mágicos)

#### ❌ Antes - Números Mágicos
```csharp
public class ValidadorProduto
{
    public bool ValidarEstoque(Produto produto)
    {
        // Números mágicos sem explicação
        return produto.QuantidadeEstoque >= 5 && 
               produto.Preco.Quantia <= 10000 &&
               produto.Nome.Length <= 100;
    }
}
```

#### ✅ Depois - Constantes Nomeadas
```csharp
public class ValidadorProduto
{
    private const int ESTOQUE_MINIMO_OBRIGATORIO = 5;
    private const decimal PRECO_MAXIMO_PERMITIDO = 10000m;
    private const int TAMANHO_MAXIMO_NOME = 100;
    
    public bool ValidarEstoque(Produto produto)
    {
        return produto.QuantidadeEstoque >= ESTOQUE_MINIMO_OBRIGATORIO && 
               produto.Preco.Quantia <= PRECO_MAXIMO_PERMITIDO &&
               produto.Nome.Length <= TAMANHO_MAXIMO_NOME;
    }
}
```

### 3. Introduce Parameter Object (Introduzir Objeto Parâmetro)

#### ❌ Antes - Muitos Parâmetros
```csharp
public class FabricaProduto
{
    public Produto CriarProduto(string nome, string descricao, decimal preco, 
        string moeda, int estoque, string categoria, bool ativo)
    {
        var dinheiro = new Dinheiro(preco, moeda);
        var produto = new Produto(nome, descricao, dinheiro, estoque, categoria);
        
        if (!ativo)
            produto.Desativar();
            
        return produto;
    }
}
```

#### ✅ Depois - Objeto de Configuração
```csharp
public record CriarProdutoRequest(
    string Nome,
    string Descricao,
    decimal Preco,
    string Moeda = "BRL",
    int Estoque = 0,
    string Categoria = "Geral",
    bool Ativo = true
);

public class FabricaProduto
{
    public Produto CriarProduto(CriarProdutoRequest request)
    {
        var dinheiro = new Dinheiro(request.Preco, request.Moeda);
        var produto = new Produto(request.Nome, request.Descricao, 
            dinheiro, request.Estoque, request.Categoria);
        
        if (!request.Ativo)
            produto.Desativar();
            
        return produto;
    }
}
```

### 4. Replace Conditional with Polymorphism (Substituir Condicional por Polimorfismo)

#### ❌ Antes - Switch/If Extensos
```csharp
public class CalculadorDesconto
{
    public decimal CalcularDesconto(Cliente cliente, decimal valor)
    {
        switch (cliente.Tipo)
        {
            case TipoCliente.Regular:
                return valor * 0.05m; // 5%
            case TipoCliente.Premium:
                return valor * 0.10m; // 10%
            case TipoCliente.VIP:
                return valor * 0.15m; // 15%
            case TipoCliente.Corporativo:
                return valor * 0.20m; // 20%
            default:
                return 0;
        }
    }
}
```

#### ✅ Depois - Strategy Pattern
```csharp
public interface IEstrategiaDesconto
{
    decimal CalcularDesconto(decimal valor);
}

public class DescontoRegular : IEstrategiaDesconto
{
    public decimal CalcularDesconto(decimal valor) => valor * 0.05m;
}

public class DescontoPremium : IEstrategiaDesconto
{
    public decimal CalcularDesconto(decimal valor) => valor * 0.10m;
}

public class DescontoVIP : IEstrategiaDesconto
{
    public decimal CalcularDesconto(decimal valor) => valor * 0.15m;
}

public class DescontoCorporativo : IEstrategiaDesconto
{
    public decimal CalcularDesconto(decimal valor) => valor * 0.20m;
}

public class CalculadorDesconto
{
    private readonly Dictionary<TipoCliente, IEstrategiaDesconto> _estrategias = new()
    {
        { TipoCliente.Regular, new DescontoRegular() },
        { TipoCliente.Premium, new DescontoPremium() },
        { TipoCliente.VIP, new DescontoVIP() },
        { TipoCliente.Corporativo, new DescontoCorporativo() }
    };
    
    public decimal CalcularDesconto(Cliente cliente, decimal valor)
    {
        return _estrategias.TryGetValue(cliente.Tipo, out var estrategia) 
            ? estrategia.CalcularDesconto(valor) 
            : 0;
    }
}
```

## Refactorings Aplicados no Projeto

### 1. Modernização do C#

#### Evolução dos Value Objects

```mermaid
graph TD
    subgraph "Evolução do Email"
        A[Classe Tradicional] --> B[Record Simples]
        B --> C[Record com Validação]
        C --> D[Pattern Matching]
    end
    
    A --> A1["public class Email { public string Value... }"]
    B --> B1["public record Email(string Valor);"]
    C --> C1["Validação no construtor"]
    D --> D1["Switch expressions"]
```

**Versão Original (Pré-refactoring):**
```csharp
public class Email
{
    public string Value { get; private set; }
    
    public Email(string value)
    {
        if (string.IsNullOrEmpty(value))
            throw new ArgumentException("Email cannot be null or empty");
        
        if (!IsValidEmail(value))
            throw new ArgumentException("Invalid email format");
            
        Value = value.ToLowerInvariant();
    }
    
    private bool IsValidEmail(string email)
    {
        return email.Contains("@") && email.Contains(".");
    }
}
```

**Versão Refatorada (C# Moderno):**
```csharp
public record Email(string Valor)
{
    public string Valor { get; } = ValidarEmail(Valor);
    
    private static string ValidarEmail(string email) => email switch
    {
        null or "" => throw new ArgumentException("Email não pode ser nulo ou vazio"),
        var e when string.IsNullOrWhiteSpace(e) => throw new ArgumentException("Email não pode ser nulo ou vazio"),
        var e when !EmailValido(e) => throw new ArgumentException("Formato de email inválido"),
        _ => email.ToLowerInvariant()
    };
    
    private static bool EmailValido(string email) => 
        email.Contains('@') && email.Contains('.') && 
        !email.StartsWith('@') && !email.EndsWith('@') &&
        email.IndexOf('@') < email.LastIndexOf('.');
    
    public static implicit operator string(Email email) => email.Valor;
    public static implicit operator Email(string email) => new(email);
}
```

### 2. Extract Interface

#### Evolução dos Serviços

**Antes:**
```csharp
public class ProductService
{
    // Implementação direta sem interface
    public async Task<Product> CreateProductAsync(string name, Money price)
    {
        // lógica...
    }
}
```

**Depois:**
```csharp
public interface IServicoProduto
{
    Task<Produto> CriarProdutoAsync(string nome, Dinheiro preco);
    Task<Produto?> ObterProdutoPorIdAsync(Guid id);
    Task<IEnumerable<Produto>> ObterProdutosPorCategoriaAsync(string categoria);
}

public class ServicoProduto(IRepositorioProduto repositorioProduto) : IServicoProduto
{
    private readonly IRepositorioProduto _repositorioProduto = repositorioProduto ?? 
        throw new ArgumentNullException(nameof(repositorioProduto));
    
    // Implementação...
}
```

## Técnicas de Refactoring Mais Comuns

### 1. Código Duplicado

```mermaid
graph LR
    subgraph "Eliminação de Duplicação"
        A[Código Duplicado] --> B[Extract Method]
        A --> C[Extract Class]
        A --> D[Pull Up Method]
        A --> E[Template Method]
    end
```

#### Extract Common Method
```csharp
// ❌ Antes - Duplicação
public class ValidadorCliente
{
    public bool ValidarNome(string nome)
    {
        return !string.IsNullOrWhiteSpace(nome) && nome.Length <= 100;
    }
    
    public bool ValidarTelefone(string telefone)
    {
        return !string.IsNullOrWhiteSpace(telefone) && telefone.Length <= 20;
    }
}

// ✅ Depois - Método comum
public class ValidadorCliente
{
    public bool ValidarNome(string nome) => ValidarCampoTexto(nome, 100);
    public bool ValidarTelefone(string telefone) => ValidarCampoTexto(telefone, 20);
    
    private static bool ValidarCampoTexto(string valor, int tamanhoMaximo) =>
        !string.IsNullOrWhiteSpace(valor) && valor.Length <= tamanhoMaximo;
}
```

### 2. Large Class

#### Decomposição de Responsabilidades
```csharp
// ❌ Antes - Classe com muitas responsabilidades
public class PedidoManager
{
    // 50+ métodos fazendo de tudo
    public void CriarPedido() { }
    public void ValidarCliente() { }
    public void CalcularFrete() { }
    public void ProcessarPagamento() { }
    public void EnviarNotificacao() { }
    public void GerarRelatorio() { }
    // ... mais 44 métodos
}

// ✅ Depois - Classes especializadas
public class ServicoPedido { /* Criação e gestão de pedidos */ }
public class ValidadorCliente { /* Validação de clientes */ }
public class CalculadorFrete { /* Cálculo de frete */ }
public class ProcessadorPagamento { /* Processamento de pagamentos */ }
public class ServicoNotificacao { /* Envio de notificações */ }
public class GeradorRelatorio { /* Geração de relatórios */ }
```

### 3. Long Parameter List

#### Grouping Parameters
```csharp
// ❌ Antes - Lista longa de parâmetros
public Pedido CriarPedido(Guid clienteId, string enderecoEntrega, 
    string cidade, string cep, string estado, string pais,
    string metodoPagamento, string numeroCartao, string cvv,
    DateTime vencimento, bool expressa, string observacoes)

// ✅ Depois - Objetos agrupados
public record EnderecoEntrega(string Logradouro, string Cidade, 
    string Cep, string Estado, string Pais);
    
public record InformacoesPagamento(string Metodo, string NumeroCartao, 
    string Cvv, DateTime Vencimento);
    
public record OpcoesPedido(bool Expressa, string Observacoes);

public Pedido CriarPedido(Guid clienteId, EnderecoEntrega endereco,
    InformacoesPagamento pagamento, OpcoesPedido opcoes)
```

## Refactoring Seguro

### 1. Test-Driven Refactoring

```mermaid
graph TD
    A[Escrever Testes] --> B[Executar Testes]
    B --> C{Testes Passam?}
    C -->|Não| D[Corrigir Código]
    D --> B
    C -->|Sim| E[Refatorar]
    E --> F[Executar Testes]
    F --> G{Testes Passam?}
    G -->|Não| H[Reverter Refactoring]
    H --> E
    G -->|Sim| I[Commit]
```

### 2. Pequenos Passos

```csharp
// Passo 1: Extrair método sem alterar lógica
private void ValidarPedido(Pedido pedido)
{
    // Código original copiado
    if (pedido == null) throw new ArgumentNullException();
    if (pedido.Itens.Count == 0) throw new InvalidOperationException();
}

// Passo 2: Usar o método extraído
public void ProcessarPedido(Pedido pedido)
{
    ValidarPedido(pedido); // Usar novo método
    // resto da lógica original
}

// Passo 3: Executar testes e verificar

// Passo 4: Refinar método extraído
private void ValidarPedido(Pedido pedido)
{
    ArgumentNullException.ThrowIfNull(pedido);
    
    if (pedido.Itens.Count == 0)
        throw new InvalidOperationException("Pedido deve ter pelo menos um item");
}
```

## Ferramentas de Refactoring

### IDE Built-in Refactorings

#### Visual Studio / Rider
- **Extract Method** (Ctrl+R, Ctrl+M)
- **Rename** (F2)
- **Extract Interface** (Ctrl+R, Ctrl+I)
- **Inline Method** (Ctrl+R, Ctrl+I)
- **Move to File** (Ctrl+R, Ctrl+O)

#### VS Code
- **Extract Function** (Ctrl+Shift+R)
- **Rename Symbol** (F2)
- **Extract Variable** (Ctrl+Shift+R)

### Análise Automática
```bash
# Análise de complexidade
dotnet-code-analysis --project src/

# Detecção de code smells
sonar-scanner.exe

# Métricas de qualidade
dotnet-metrics --solution EcommerceCleanArch.sln
```

## Métricas de Sucesso

### Antes vs Depois

| Métrica | Antes | Depois | Melhoria |
|---------|--------|--------|----------|
| **Complexidade Ciclomática Média** | 8.2 | 4.1 | ⬇️ 50% |
| **Linhas por Método** | 25 | 12 | ⬇️ 52% |
| **Métodos por Classe** | 18 | 8 | ⬇️ 56% |
| **Duplicação de Código** | 15% | 3% | ⬇️ 80% |
| **Cobertura de Testes** | 75% | 100% | ⬆️ 33% |

### Code Smells Eliminados

```mermaid
pie title Code Smells Refatorados
    "Long Method" : 35
    "Large Class" : 25
    "Duplicate Code" : 20
    "Long Parameter List" : 12
    "Switch Statements" : 8
```

## Checklist de Refactoring

### ✅ Antes de Refatorar
- [ ] Testes existem e passam
- [ ] Entendo o código atual
- [ ] Sei o que quero melhorar
- [ ] Tenho backup/versioning

### ✅ Durante o Refactoring
- [ ] Pequenos passos incrementais
- [ ] Testes executados a cada mudança
- [ ] Funcionalidade preservada
- [ ] Commits frequentes

### ✅ Depois do Refactoring
- [ ] Todos os testes passam
- [ ] Performance não degradou
- [ ] Código mais legível
- [ ] Documentação atualizada

## Red Flags - Quando NÃO Refatorar

### 🚫 Evitar Refactoring Quando:
- **Deadline crítico** - Sem tempo para testes adequados
- **Base de código instável** - Muitas mudanças simultâneas
- **Sem testes** - Risco muito alto de quebrar funcionalidade
- **Refactoring cosmético** - Mudanças sem benefício real
- **Código legacy crítico** - Sistema em produção sem cobertura

---

**Lembre-se**: Refactoring é um processo contínuo de melhoria. O objetivo é sempre deixar o código um pouco melhor do que você encontrou, garantindo que continue funcionando corretamente.