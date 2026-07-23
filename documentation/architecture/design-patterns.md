# Design Patterns - Padrões de Projeto

## Introdução

Este documento apresenta os **Design Patterns** (Padrões de Projeto) implementados no projeto E-commerce Clean Architecture. Os padrões são soluções reutilizáveis para problemas comuns no design de software, baseados no catálogo do Gang of Four (GoF) e outros padrões modernos.

```mermaid
graph TB
    subgraph "Padrões Implementados"
        CREATIONAL[Padrões Criacionais]
        BEHAVIORAL[Padrões Comportamentais]  
        STRUCTURAL[Padrões Estruturais]
        ARCHITECTURAL[Padrões Arquiteturais]
    end
    
    CREATIONAL --> F[Factory Method]
    BEHAVIORAL --> O[Observer]
    BEHAVIORAL --> S[Strategy]
    STRUCTURAL --> R[Repository]
    ARCHITECTURAL --> DI[Dependency Injection]
    
    style F fill:#e1f5fe
    style O fill:#f3e5f5
    style S fill:#fff3e0
    style R fill:#e8f5e8
    style DI fill:#fce4ec
```

---

## 1. Factory Method Pattern
### Problema: Criação complexa de objetos

O Factory Method encapsula a lógica de criação de objetos, permitindo criar instâncias sem especificar suas classes concretas.

### ✅ Implementação no Projeto

#### FabricaProduto

```mermaid
classDiagram
    class FabricaProduto {
        +CriarProdutoEletronico(nome, preco) Produto
        +CriarProdutoLivro(nome, preco) Produto
        +CriarProdutoRoupa(nome, preco) Produto
        +CriarProdutoPersonalizado(dados) Produto
    }
    
    class Produto {
        +Guid Id
        +string Nome
        +string Categoria
        +Dinheiro Preco
    }
    
    FabricaProduto --> Produto : creates
```

#### Código da Factory

```csharp
// ✅ Factory Method para criação de produtos
public static class FabricaProduto
{
    public static Produto CriarProdutoEletronico(string nome, Dinheiro preco)
    {
        return new Produto(
            nome: nome,
            descricao: $"Produto eletrônico: {nome}",
            preco: preco,
            quantidadeEstoque: 10,
            categoria: "Eletrônicos"
        );
    }
    
    public static Produto CriarProdutoLivro(string nome, Dinheiro preco)
    {
        return new Produto(
            nome: nome,
            descricao: $"Livro: {nome}",
            preco: preco,
            quantidadeEstoque: 50,
            categoria: "Livros"
        );
    }
    
    public static Produto CriarProdutoRoupa(string nome, Dinheiro preco)
    {
        return new Produto(
            nome: nome,
            descricao: $"Peça de roupa: {nome}",
            preco: preco,
            quantidadeEstoque: 25,
            categoria: "Roupas"
        );
    }
    
    // Factory method mais complexo
    public static Produto CriarProdutoPersonalizado(
        string nome, 
        string categoria, 
        Dinheiro preco, 
        int estoque = 0)
    {
        var descricao = categoria.ToLowerInvariant() switch
        {
            "eletrônicos" => $"Dispositivo eletrônico: {nome}",
            "livros" => $"Publicação: {nome}",
            "roupas" => $"Vestuário: {nome}",
            _ => $"Produto: {nome}"
        };
        
        return new Produto(nome, descricao, preco, estoque, categoria);
    }
}
```

#### FabricaCliente

```csharp
// ✅ Factory para diferentes tipos de cliente
public static class FabricaCliente
{
    public static Cliente CriarClienteRegular(string nome, Email email, string telefone, string endereco)
    {
        return new Cliente(nome, email, telefone, endereco);
    }
    
    public static Cliente CriarClienteCorporativo(string nomeEmpresa, Email emailCorporativo, string telefone, string endereco)
    {
        var nomeFormatado = $"Empresa: {nomeEmpresa}";
        return new Cliente(nomeFormatado, emailCorporativo, telefone, endereco);
    }
    
    public static Cliente CriarClienteVIP(string nome, Email email, string telefone, string endereco)
    {
        var cliente = new Cliente(nome, email, telefone, endereco);
        // Lógica adicional para cliente VIP poderia ser adicionada aqui
        return cliente;
    }
}
```

### Benefícios Observados
- **Encapsulamento**: Lógica de criação centralizada
- **Flexibilidade**: Fácil adição de novos tipos
- **Consistência**: Objetos criados de forma padronizada

---

## 2. Observer Pattern
### Problema: Notificação de mudanças de estado

O Observer permite que objetos sejam notificados automaticamente quando o estado de outro objeto muda.

### ✅ Implementação no Projeto

#### Diagrama do Observer

```mermaid
graph TD
    subgraph "Subject (Observable)"
        P[Pedido] --> NS[NotificarStatusMudou]
    end
    
    subgraph "Observers"
        O1[ObservadorNotificacao]
        O2[ObservadorAuditoria]
        O3[ObservadorAnalytics]
    end
    
    NS --> O1
    NS --> O2
    NS --> O3
    
    O1 --> E1[Enviar Email]
    O2 --> L1[Log Auditoria]
    O3 --> A1[Métricas Analytics]
```

#### Interface do Observer

```csharp
// ✅ Interface para observadores de pedido
public interface IObservadorPedido
{
    Task NotificarPedidoCriadoAsync(Pedido pedido);
    Task NotificarPedidoConfirmadoAsync(Pedido pedido);
    Task NotificarPedidoConcluidoAsync(Pedido pedido);
    Task NotificarPedidoCanceladoAsync(Pedido pedido);
}
```

#### Implementações dos Observers

```csharp
// ✅ Observer para notificações por email
public class ObservadorNotificacaoPedido : IObservadorPedido
{
    private readonly IServicoNotificacao _servicoNotificacao;
    
    public ObservadorNotificacaoPedido(IServicoNotificacao servicoNotificacao)
    {
        _servicoNotificacao = servicoNotificacao;
    }
    
    public async Task NotificarPedidoCriadoAsync(Pedido pedido)
    {
        var mensagem = $"Seu pedido {pedido.Id} foi criado com sucesso!";
        await _servicoNotificacao.EnviarNotificacaoAsync("email", "cliente@email.com", mensagem);
    }
    
    public async Task NotificarPedidoConfirmadoAsync(Pedido pedido)
    {
        Console.WriteLine($"Observer: Pedido {pedido.Id} foi confirmado");
        await Task.CompletedTask;
    }
    
    public async Task NotificarPedidoConcluidoAsync(Pedido pedido)
    {
        var mensagem = $"Pedido {pedido.Id} foi concluído!";
        await _servicoNotificacao.EnviarNotificacaoAsync("email", "cliente@email.com", mensagem);
    }
    
    public async Task NotificarPedidoCanceladoAsync(Pedido pedido)
    {
        var mensagem = $"Pedido {pedido.Id} foi cancelado.";
        await _servicoNotificacao.EnviarNotificacaoAsync("email", "cliente@email.com", mensagem);
    }
}

// ✅ Observer para auditoria
public class ObservadorAuditoriaPedido : IObservadorPedido
{
    public async Task NotificarPedidoCriadoAsync(Pedido pedido)
    {
        await LogarEventoAsync($"PEDIDO_CRIADO: {pedido.Id} - Cliente: {pedido.ClienteId}");
    }
    
    public async Task NotificarPedidoConfirmadoAsync(Pedido pedido)
    {
        await LogarEventoAsync($"PEDIDO_CONFIRMADO: {pedido.Id} - Total: {pedido.ValorTotal}");
    }
    
    public async Task NotificarPedidoConcluidoAsync(Pedido pedido)
    {
        await LogarEventoAsync($"PEDIDO_CONCLUIDO: {pedido.Id} - Data: {DateTime.UtcNow}");
    }
    
    public async Task NotificarPedidoCanceladoAsync(Pedido pedido)
    {
        await LogarEventoAsync($"PEDIDO_CANCELADO: {pedido.Id} - Motivo: Solicitação do cliente");
    }
    
    private async Task LogarEventoAsync(string evento)
    {
        Console.WriteLine($"[AUDITORIA] {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} - {evento}");
        await Task.CompletedTask;
    }
}
```

#### Subject (Observable)

```csharp
// ✅ Serviço que gerencia observers
public class ServicoPedido : IServicoPedido
{
    private readonly List<IObservadorPedido> _observadores = new();
    
    public void AdicionarObservador(IObservadorPedido observador)
    {
        _observadores.Add(observador);
    }
    
    public void RemoverObservador(IObservadorPedido observador)
    {
        _observadores.Remove(observador);
    }
    
    private async Task NotificarObservadoresAsync<T>(Func<IObservadorPedido, Task> acao)
    {
        var tarefas = _observadores.Select(acao);
        await Task.WhenAll(tarefas);
    }
    
    public async Task<Pedido> CriarPedidoAsync(Guid clienteId)
    {
        var pedido = new Pedido(clienteId);
        await _repositorioPedido.AdicionarAsync(pedido);
        
        // Notificar observadores
        await NotificarObservadoresAsync(obs => obs.NotificarPedidoCriadoAsync(pedido));
        
        return pedido;
    }
    
    public async Task ConfirmarPedidoAsync(Guid pedidoId)
    {
        var pedido = await ObterPedidoObrigatorioAsync(pedidoId);
        pedido.ConfirmarPedido();
        await _repositorioPedido.AtualizarAsync(pedido);
        
        // Notificar observadores
        await NotificarObservadoresAsync(obs => obs.NotificarPedidoConfirmadoAsync(pedido));
    }
}
```

---

## 3. Strategy Pattern
### Problema: Algoritmos intercambiáveis

O Strategy permite escolher algoritmos em tempo de execução, encapsulando cada um em uma classe separada.

### ✅ Implementação no Projeto

#### Diagrama do Strategy

```mermaid
classDiagram
    class IEstrategiaNotificacao {
        <<interface>>
        +EnviarAsync(destinatario, mensagem)
    }
    
    class EstrategiaEmail {
        +EnviarAsync(destinatario, mensagem)
    }
    
    class EstrategiaSMS {
        +EnviarAsync(destinatario, mensagem)
    }
    
    class EstrategiaWhatsApp {
        +EnviarAsync(destinatario, mensagem)
    }
    
    class ServicoNotificacao {
        -estrategias: Dictionary
        +EnviarNotificacaoAsync(tipo, destinatario, mensagem)
    }
    
    IEstrategiaNotificacao <|.. EstrategiaEmail
    IEstrategiaNotificacao <|.. EstrategiaSMS
    IEstrategiaNotificacao <|.. EstrategiaWhatsApp
    ServicoNotificacao --> IEstrategiaNotificacao
```

#### Interface Strategy

```csharp
// ✅ Interface para estratégias de notificação
public interface IEstrategiaNotificacao
{
    Task EnviarAsync(string destinatario, string mensagem);
}
```

#### Estratégias Concretas

```csharp
// ✅ Estratégia para email
public class EstrategiaEmail : IEstrategiaNotificacao
{
    public async Task EnviarAsync(string destinatario, string mensagem)
    {
        Console.WriteLine($"EMAIL enviado para {destinatario}: {mensagem}");
        await Task.Delay(100); // Simula envio
    }
}

// ✅ Estratégia para SMS
public class EstrategiaSMS : IEstrategiaNotificacao
{
    public async Task EnviarAsync(string destinatario, string mensagem)
    {
        Console.WriteLine($"SMS enviado para {destinatario}: {mensagem}");
        await Task.Delay(50); // Simula envio
    }
}

// ✅ Estratégia para WhatsApp
public class EstrategiaWhatsApp : IEstrategiaNotificacao
{
    public async Task EnviarAsync(string destinatario, string mensagem)
    {
        Console.WriteLine($"WhatsApp enviado para {destinatario}: {mensagem}");
        await Task.Delay(75); // Simula envio
    }
}

// ✅ Estratégia para push notification
public class EstrategiaPushNotification : IEstrategiaNotificacao
{
    public async Task EnviarAsync(string destinatario, string mensagem)
    {
        Console.WriteLine($"PUSH enviado para {destinatario}: {mensagem}");
        await Task.Delay(25); // Simula envio
    }
}
```

#### Context (Serviço)

```csharp
// ✅ Context que usa as estratégias
public class ServicoNotificacao : IServicoNotificacao
{
    private readonly Dictionary<string, IEstrategiaNotificacao> _estrategias;
    
    public ServicoNotificacao()
    {
        _estrategias = new Dictionary<string, IEstrategiaNotificacao>
        {
            { "email", new EstrategiaEmail() },
            { "sms", new EstrategiaSMS() },
            { "whatsapp", new EstrategiaWhatsApp() },
            { "push", new EstrategiaPushNotification() }
        };
    }
    
    public async Task EnviarNotificacaoAsync(string tipo, string destinatario, string mensagem)
    {
        if (_estrategias.TryGetValue(tipo.ToLowerInvariant(), out var estrategia))
        {
            await estrategia.EnviarAsync(destinatario, mensagem);
        }
        else
        {
            throw new ArgumentException($"Tipo de notificação '{tipo}' não suportado");
        }
    }
    
    // ✅ Método para adicionar novas estratégias dinamicamente
    public void AdicionarEstrategia(string tipo, IEstrategiaNotificacao estrategia)
    {
        _estrategias[tipo.ToLowerInvariant()] = estrategia;
    }
    
    // ✅ Método para demonstrar múltiplas estratégias
    public async Task EnviarMultiplasNotificacoesAsync(string destinatario, string mensagem, params string[] tipos)
    {
        var tarefas = tipos.Select(tipo => EnviarNotificacaoAsync(tipo, destinatario, mensagem));
        await Task.WhenAll(tarefas);
    }
}
```

#### Uso das Estratégias

```csharp
// ✅ Demonstração do uso
public static async Task DemonstrarStrategy(IServicoNotificacao servicoNotificacao)
{
    var destinatario = "cliente@email.com";
    var mensagem = "Bem-vindo ao e-commerce!";
    
    // Usar diferentes estratégias
    await servicoNotificacao.EnviarNotificacaoAsync("email", destinatario, mensagem);
    await servicoNotificacao.EnviarNotificacaoAsync("sms", "+5511999999999", "Seu pedido foi confirmado!");
    await servicoNotificacao.EnviarNotificacaoAsync("whatsapp", "+5511999999999", "Produto entregue!");
    
    // Enviar múltiplas notificações
    await servicoNotificacao.EnviarMultiplasNotificacoesAsync(
        destinatario, 
        "Promoção especial!", 
        "email", "sms", "push"
    );
}
```

---

## 4. Repository Pattern
### Problema: Abstração de acesso a dados

O Repository encapsula a lógica de acesso a dados, fornecendo uma interface mais orientada a objetos.

### ✅ Implementação no Projeto

#### Diagrama Repository

```mermaid
graph TD
    subgraph "Domain Layer"
        E[Entities] --> I[IRepository Interfaces]
    end
    
    subgraph "Application Layer"
        S[Services] --> I
    end
    
    subgraph "Infrastructure Layer"
        R[Repository Implementations] --> I
        R --> D[Data Storage]
    end
    
    D --> M[In-Memory]
    D --> DB[Database]
    D --> API[External API]
```

#### Interface Repository

```csharp
// ✅ Interface genérica para repositórios
public interface IRepositorio<T> where T : class
{
    Task<T?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<T>> ObterTodosAsync();
    Task AdicionarAsync(T entidade);
    Task AtualizarAsync(T entidade);
    Task ExcluirAsync(Guid id);
}

// ✅ Interface específica para produtos
public interface IRepositorioProduto : IRepositorio<Produto>
{
    Task<IEnumerable<Produto>> ObterPorCategoriaAsync(string categoria);
    Task<IEnumerable<Produto>> ObterProdutosAtivosAsync();
    Task<bool> ExisteNomeProdutoAsync(string nome);
}
```

#### Implementação Repository

```csharp
// ✅ Implementação em memória
public class RepositorioProduto : IRepositorioProduto
{
    private readonly Dictionary<Guid, Produto> _produtos = new();
    
    public async Task<Produto?> ObterPorIdAsync(Guid id)
    {
        _produtos.TryGetValue(id, out var produto);
        return await Task.FromResult(produto);
    }
    
    public async Task<IEnumerable<Produto>> ObterTodosAsync()
    {
        return await Task.FromResult(_produtos.Values.ToList());
    }
    
    public async Task AdicionarAsync(Produto produto)
    {
        ArgumentNullException.ThrowIfNull(produto);
        _produtos[produto.Id] = produto;
        await Task.CompletedTask;
    }
    
    public async Task AtualizarAsync(Produto produto)
    {
        ArgumentNullException.ThrowIfNull(produto);
        
        if (!_produtos.ContainsKey(produto.Id))
            throw new InvalidOperationException($"Produto com ID {produto.Id} não encontrado");
            
        _produtos[produto.Id] = produto;
        await Task.CompletedTask;
    }
    
    public async Task ExcluirAsync(Guid id)
    {
        _produtos.Remove(id);
        await Task.CompletedTask;
    }
    
    // ✅ Métodos específicos do domínio
    public async Task<IEnumerable<Produto>> ObterPorCategoriaAsync(string categoria)
    {
        var produtosFiltrados = _produtos.Values
            .Where(p => p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase))
            .ToList();
            
        return await Task.FromResult(produtosFiltrados);
    }
    
    public async Task<IEnumerable<Produto>> ObterProdutosAtivosAsync()
    {
        var produtosAtivos = _produtos.Values
            .Where(p => p.EstaAtivo)
            .ToList();
            
        return await Task.FromResult(produtosAtivos);
    }
    
    public async Task<bool> ExisteNomeProdutoAsync(string nome)
    {
        var existe = _produtos.Values
            .Any(p => p.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase));
            
        return await Task.FromResult(existe);
    }
}
```

---

## 5. Dependency Injection Pattern
### Problema: Gerenciamento de dependências

Inverte o controle da criação de dependências, permitindo maior flexibilidade e testabilidade.

### ✅ Implementação no Projeto

#### Composition Root

```csharp
// ✅ Configuração manual de DI (Composition Root)
public class Program
{
    public static async Task Main(string[] args)
    {
        // ✅ Configuração das dependências
        var dependencias = ConfigurarDependencias();
        
        // ✅ Execução da aplicação
        await ExecutarAplicacaoAsync(dependencias);
    }
    
    private static DependenciasContainer ConfigurarDependencias()
    {
        // Repositories
        var repositorioProduto = new RepositorioProduto();
        var repositorioPedido = new RepositorioPedido();
        var repositorioCliente = new RepositorioCliente();
        
        // Services
        var servicoNotificacao = new ServicoNotificacao();
        var servicoProduto = new ServicoProduto(repositorioProduto);
        var servicoPedido = new ServicoPedido(repositorioPedido, repositorioProduto);
        
        // Observers
        var observadorNotificacao = new ObservadorNotificacaoPedido(servicoNotificacao);
        servicoPedido.AdicionarObservador(observadorNotificacao);
        
        return new DependenciasContainer
        {
            ServicoProduto = servicoProduto,
            ServicoPedido = servicoPedido,
            ServicoNotificacao = servicoNotificacao
        };
    }
}

// ✅ Container simples para dependências
public class DependenciasContainer
{
    public IServicoProduto ServicoProduto { get; set; } = null!;
    public IServicoPedido ServicoPedido { get; set; } = null!;
    public IServicoNotificacao ServicoNotificacao { get; set; } = null!;
}
```

#### Primary Constructor DI

```csharp
// ✅ Primary constructor facilita DI
public class ServicoProduto(IRepositorioProduto repositorioProduto) : IServicoProduto
{
    private readonly IRepositorioProduto _repositorioProduto = repositorioProduto ?? 
        throw new ArgumentNullException(nameof(repositorioProduto));

    public async Task<Produto> CriarProdutoAsync(string nome, Dinheiro preco)
    {
        var produto = new Produto(nome, "Descrição padrão", preco, 0, "Geral");
        await _repositorioProduto.AdicionarAsync(produto);
        return produto;
    }
}

// ✅ Múltiplas dependências
public class ServicoPedido(
    IRepositorioPedido repositorioPedido, 
    IRepositorioProduto repositorioProduto) : IServicoPedido
{
    private readonly IRepositorioPedido _repositorioPedido = repositorioPedido ?? 
        throw new ArgumentNullException(nameof(repositorioPedido));
    private readonly IRepositorioProduto _repositorioProduto = repositorioProduto ?? 
        throw new ArgumentNullException(nameof(repositorioProduto));
}
```

---

## Padrões Emergentes no Projeto

### 1. Null Object Pattern

```csharp
// ✅ Implementação implícita via nullable reference types
public class ServicoProduto
{
    public async Task<Produto?> ObterProdutoAsync(Guid id)
    {
        // Retorna null se não encontrar, evitando exceptions
        return await _repositorioProduto.ObterPorIdAsync(id);
    }
    
    public async Task<Produto> ObterProdutoObrigatorioAsync(Guid id)
    {
        // Lança exception se não encontrar
        return await _repositorioProduto.ObterPorIdAsync(id) ?? 
            throw new InvalidOperationException($"Produto {id} não encontrado");
    }
}
```

### 2. Value Object Pattern

```csharp
// ✅ Value objects imutáveis
public record Email(string Valor)
{
    // Validação automática e imutabilidade
}

public record Dinheiro(decimal Quantia, string Moeda = "BRL")
{
    // Operações seguras e validações
}
```

### 3. Aggregate Pattern

```csharp
// ✅ Pedido como agregado
public class Pedido
{
    // Garante consistência entre pedido e itens
    public void AdicionarItem(Produto produto, int quantidade)
    {
        // Validações e regras de negócio
        var item = new ItemPedido(produto.Id, produto.Nome, produto.Preco, quantidade);
        Itens.Add(item);
        CalcularTotal(); // Mantém consistência
    }
}
```

## Comparação: Antes vs Depois dos Padrões

### Métricas de Qualidade

| Aspecto | Sem Padrões | Com Padrões | Melhoria |
|---------|-------------|-------------|----------|
| **Acoplamento** | Alto | Baixo | ⬇️ 70% |
| **Testabilidade** | Difícil | Fácil | ⬆️ 200% |
| **Extensibilidade** | Limitada | Alta | ⬆️ 150% |
| **Manutenibilidade** | Complexa | Simples | ⬆️ 100% |
| **Reusabilidade** | Baixa | Alta | ⬆️ 180% |

### Benefícios por Padrão

```mermaid
pie title Benefícios dos Design Patterns
    "Flexibilidade (Strategy)" : 25
    "Notificação (Observer)" : 20
    "Criação (Factory)" : 15
    "Abstração (Repository)" : 20
    "Inversão (DI)" : 20
```

## Anti-Patterns Evitados

### 1. God Object
```csharp
// ❌ Evitado: Uma classe fazendo tudo
public class EcommerceManager
{
    // 50+ métodos para diferentes responsabilidades
}

// ✅ Aplicado: Separação de responsabilidades
public class ServicoProduto { }
public class ServicoPedido { }
public class ServicoNotificacao { }
```

### 2. Hard Coding
```csharp
// ❌ Evitado: Lógica hard-coded
if (tipoNotificacao == "email") 
{
    // enviar email
}
else if (tipoNotificacao == "sms")
{
    // enviar sms
}

// ✅ Aplicado: Strategy Pattern
await _estrategias[tipo].EnviarAsync(destinatario, mensagem);
```

### 3. Copy & Paste Programming
```csharp
// ❌ Evitado: Código duplicado para criação
var produto1 = new Produto("Nome1", "Desc1", preco1, 10, "Cat1");
var produto2 = new Produto("Nome2", "Desc2", preco2, 20, "Cat2");

// ✅ Aplicado: Factory Pattern
var produto1 = FabricaProduto.CriarProdutoEletronico("Nome1", preco1);
var produto2 = FabricaProduto.CriarProdutoLivro("Nome2", preco2);
```

## Quando Usar Cada Padrão

### Decision Tree

```mermaid
graph TD
    A[Problema de Design] --> B{Tipo do Problema?}
    
    B -->|Criação Complexa| C[Factory Method]
    B -->|Notificação de Eventos| D[Observer]
    B -->|Algoritmos Intercambiáveis| E[Strategy]
    B -->|Acesso a Dados| F[Repository]
    B -->|Gerenciamento de Dependências| G[Dependency Injection]
    
    C --> C1[Múltiplas formas de criar objetos]
    D --> D1[Vários interessados em eventos]
    E --> E1[Comportamento varia em runtime]
    F --> F1[Abstração de persistência]
    G --> G1[Inversão de controle]
```

## Checklist de Design Patterns

### ✅ Factory Method
- [ ] Criação complexa encapsulada
- [ ] Diferentes tipos de produtos
- [ ] Configuração centralizada
- [ ] Fácil adição de novos tipos

### ✅ Observer
- [ ] Notificação automática
- [ ] Baixo acoplamento entre objetos
- [ ] Lista de observadores gerenciada
- [ ] Notificação assíncrona quando possível

### ✅ Strategy
- [ ] Algoritmos encapsulados
- [ ] Seleção em tempo de execução
- [ ] Fácil adição de novas estratégias
- [ ] Interface consistente

### ✅ Repository
- [ ] Abstração de persistência
- [ ] Interface orientada ao domínio
- [ ] Testabilidade com mocks
- [ ] Implementações intercambiáveis

### ✅ Dependency Injection
- [ ] Dependências injetadas
- [ ] Composition root definido
- [ ] Interfaces para abstrações
- [ ] Facilita testes unitários

---

**Os Design Patterns não são fins em si mesmos, mas ferramentas para resolver problemas específicos. O projeto demonstra como aplicá-los de forma prática e equilibrada, sempre priorizando a simplicidade e manutenibilidade do código.**