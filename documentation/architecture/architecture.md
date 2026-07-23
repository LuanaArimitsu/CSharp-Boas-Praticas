# Arquitetura do Sistema

## Visão Geral

O projeto E-commerce Clean Architecture implementa os princípios da **Clean Architecture** proposta por Robert C. Martin (Uncle Bob), organizando o código em camadas bem definidas com responsabilidades específicas e baixo acoplamento.

## Diagrama da Arquitetura

```mermaid
graph TB
    subgraph "Clean Architecture Layers"
        UI[Presentation Layer]
        APP[Application Layer]
        DOM[Domain Layer]
        INF[Infrastructure Layer]
    end
    
    subgraph "External"
        DB[(Database)]
        API[External APIs]
        FILE[File System]
    end
    
    UI --> APP
    APP --> DOM
    APP --> INF
    INF --> DB
    INF --> API
    INF --> FILE
    
    DOM -.-> DOM
    
    classDef domain fill:#e1f5fe
    classDef application fill:#f3e5f5
    classDef infrastructure fill:#fff3e0
    classDef presentation fill:#e8f5e8
    
    class DOM domain
    class APP application
    class INF infrastructure
    class UI presentation
```

## Estrutura de Camadas

### 1. Domain Layer (Camada de Domínio)
**Localização**: `src/Domain/`

A camada mais interna, contendo as regras de negócio fundamentais.

```mermaid
graph LR
    subgraph "Domain Layer"
        ENT[Entities]
        VO[Value Objects]
        INT[Interfaces]
        FAC[Factories]
    end
    
    ENT --> VO
    FAC --> ENT
    FAC --> VO
    INT -.-> ENT
```

**Responsabilidades:**
- Entidades de negócio (`Cliente`, `Produto`, `Pedido`)
- Value Objects (`Email`, `Dinheiro`)
- Regras de negócio core
- Interfaces de repositórios
- Factories para criação de objetos complexos

**Características:**
- ✅ Não depende de nenhuma outra camada
- ✅ Contém apenas lógica de negócio pura
- ✅ Independente de frameworks e tecnologias

### 2. Application Layer (Camada de Aplicação)
**Localização**: `src/Application/`

Orquestra as operações e coordena o fluxo de dados.

```mermaid
graph LR
    subgraph "Application Layer"
        SERV[Services]
        IFACE[Interfaces]
        OBS[Observers]
    end
    
    SERV --> IFACE
    OBS --> SERV
```

**Responsabilidades:**
- Serviços de aplicação (`ServicoProduto`, `ServicoPedido`)
- Orquestração de casos de uso
- Implementação de observers
- Coordenação entre camadas

**Características:**
- ✅ Depende apenas da camada Domain
- ✅ Define interfaces para infraestrutura
- ✅ Implementa casos de uso específicos

### 3. Infrastructure Layer (Camada de Infraestrutura)
**Localização**: `src/Infrastructure/`

Implementa detalhes técnicos e integração com recursos externos.

```mermaid
graph LR
    subgraph "Infrastructure Layer"
        REPO[Repositories]
        DATA[Data Access]
        EXT[External Services]
    end
    
    REPO --> DATA
    EXT --> DATA
```

**Responsabilidades:**
- Implementação de repositórios
- Acesso a dados (atualmente in-memory)
- Integração com APIs externas
- Persistência e recuperação de dados

**Características:**
- ✅ Implementa interfaces definidas nas camadas internas
- ✅ Contém detalhes de implementação
- ✅ Pode ser substituída sem afetar o negócio

### 4. Presentation Layer (Camada de Apresentação)
**Localização**: `src/Program.cs`

Interface com o usuário e entrada do sistema.

```mermaid
graph LR
    subgraph "Presentation Layer"
        CLI[Console Interface]
        DEMO[Demo Application]
        DI[Dependency Injection]
    end
    
    CLI --> DEMO
    DI --> CLI
```

**Responsabilidades:**
- Interface de usuário (console)
- Configuração de dependências
- Demonstração das funcionalidades
- Ponto de entrada da aplicação

## Fluxo de Dependências

```mermaid
graph TD
    P[Presentation] --> A[Application]
    A --> D[Domain]
    I[Infrastructure] --> D
    A --> I
    
    classDef inward fill:#e1f5fe
    classDef outward fill:#fff3e0
    
    class D inward
    class A,I outward
    class P outward
```

### Regra de Dependência
- **Camadas externas** podem depender de **camadas internas**
- **Camadas internas** NUNCA dependem de **camadas externas**
- Dependências sempre apontam para o centro (Domain)

## Vantagens da Arquitetura

### 1. **Testabilidade**
- Cada camada pode ser testada isoladamente
- Mocks e stubs podem substituir dependências externas
- 127 testes unitários cobrindo todas as camadas

### 2. **Manutenibilidade**
- Separação clara de responsabilidades
- Baixo acoplamento entre camadas
- Alto coesão dentro de cada camada

### 3. **Flexibilidade**
- Fácil substituição de implementações
- Adição de novas funcionalidades sem quebrar existentes
- Múltiplas interfaces (console, web, API) podem ser adicionadas

### 4. **Independência de Framework**
- Lógica de negócio isolada de detalhes técnicos
- Facilita migração de tecnologias
- Reduz vendor lock-in

## Padrões Arquiteturais Implementados

### Design Patterns em Funcionamento

#### 🏭 Factory Method Pattern
```csharp
// Criação encapsulada de produtos por categoria
public static class FabricaProduto
{
    public static Produto CriarProdutoEletronico(string nome, Dinheiro preco) { }
    public static Produto CriarProdutoLivro(string nome, Dinheiro preco) { }
    public static Produto CriarProdutoRoupa(string nome, Dinheiro preco) { }
}

// Criação especializada de clientes
public static class FabricaCliente
{
    public static Cliente CriarClienteRegular(...) { }
    public static Cliente CriarClienteCorporativo(...) { }
    public static Cliente CriarClienteVIP(...) { }
}
```

#### 👁️ Observer Pattern
```csharp
// Sistema de notificação automática
public class ServicoPedido
{
    private readonly List<IObservadorPedido> _observadores = new();
    
    public async Task CriarPedidoAsync(Guid clienteId)
    {
        var pedido = new Pedido(clienteId);
        await NotificarObservadoresAsync(obs => obs.NotificarPedidoCriadoAsync(pedido));
    }
}

// Observadores especializados
- ObservadorNotificacaoPedido (notificações por email/SMS)
- ObservadorAuditoriaPedido (logs de auditoria)
```

#### 📡 Strategy Pattern
```csharp
// Estratégias intercambiáveis de notificação
public class ServicoNotificacao
{
    private readonly Dictionary<string, IEstrategiaNotificacao> _estrategias;
    
    public async Task EnviarNotificacaoAsync(string tipo, string destinatario, string mensagem)
    {
        await _estrategias[tipo].EnviarAsync(destinatario, mensagem);
    }
}

// Estratégias implementadas: Email, SMS, WhatsApp, Push
```

### Dependency Inversion Principle (DIP)
```csharp
// Application depende de abstração, não de implementação
public class ServicoProduto(IRepositorioProduto repositorioProduto)
{
    // Infrastructure implementa a interface
}
```

### Repository Pattern
```csharp
// Interface definida no Domain
public interface IRepositorioProduto
{
    Task<Produto?> ObterPorIdAsync(Guid id);
    Task AdicionarAsync(Produto produto);
    Task<IEnumerable<Produto>> ObterPorCategoriaAsync(string categoria);
}

// Implementação na Infrastructure
public class RepositorioProduto : IRepositorioProduto
{
    // Implementação específica (atualmente in-memory)
}
```

### Domain-Driven Design (DDD)
- **Entidades** com identidade (`Produto`, `Cliente`, `Pedido`)
- **Value Objects** imutáveis (`Email`, `Dinheiro`, `ItemPedido`)
- **Agregados** com regras de consistência (`Pedido` + `ItemPedido`)
- **Factories** para criação complexa (`FabricaProduto`, `FabricaCliente`)
- **Domain Services** para lógica que não pertence a uma entidade específica

## Aplicação Demonstrativa Integrada

### Fluxo Completo dos Patterns
A aplicação console (`Program.cs`) demonstra todos os patterns trabalhando em conjunto:

```mermaid
sequenceDiagram
    participant U as Usuario
    participant P as Program
    participant F as Factories
    participant S as ServicoPedido
    participant O as Observers
    participant N as Strategies
    
    U->>P: Escolher opção 4 (Demo Patterns)
    P->>F: CriarProdutoEletronico()
    F-->>P: Produto criado
    P->>S: CriarPedidoAsync()
    S->>O: NotificarObservadoresAsync()
    O->>N: EnviarNotificacaoAsync()
    N-->>O: Notificação enviada
    O-->>S: Notificação processada
    S-->>P: Pedido criado
    P-->>U: Demo concluída
```

### Menu Interativo
O sistema oferece 4 opções que demonstram diferentes aspectos:

1. **Gestão de Produtos** - Repository + Services
2. **Gestão de Clientes** - Factory + Repository
3. **Gestão de Pedidos** - Observer + Strategy
4. **Demo Design Patterns** - Todos os patterns integrados

### Integração dos Patterns

#### Factory → Repository → Service → Observer → Strategy
```csharp
// 1. Factory cria produtos especializados
var notebook = FabricaProduto.CriarProdutoEletronico("Notebook", new Dinheiro(2500));

// 2. Repository persiste (in-memory)
await repositorioProduto.AdicionarAsync(notebook);

// 3. Service orquestra operações
var pedido = await servicoPedido.CriarPedidoAsync(clienteId);

// 4. Observer captura eventos automaticamente
// ObservadorNotificacaoPedido é notificado

// 5. Strategy processa notificação
await servicoNotificacao.EnviarNotificacaoAsync("email", "cliente@email.com", "Pedido criado!");
```

### Composição Manual de DI
O projeto demonstra como configurar dependências manualmente sem container IoC:

```csharp
private static DependenciasContainer ConfigurarDependencias()
{
    // Repositories (Infrastructure)
    var repositorioProduto = new RepositorioProduto();
    var repositorioPedido = new RepositorioPedido();
    
    // Strategies (Application)
    var servicoNotificacao = new ServicoNotificacao();
    
    // Services (Application)
    var servicoPedido = new ServicoPedido(repositorioPedido, repositorioProduto);
    
    // Observers (Application)
    var observadorNotificacao = new ObservadorNotificacaoPedido(servicoNotificacao);
    var observadorAuditoria = new ObservadorAuditoriaPedido();
    
    // Configuração Observer Pattern
    servicoPedido.AdicionarObservador(observadorNotificacao);
    servicoPedido.AdicionarObservador(observadorAuditoria);
    
    return new DependenciasContainer { ... };
}
```

## Próximos Passos

### Evoluções Possíveis
1. **Adicionar camada de API** (Web API REST)
2. **Implementar banco de dados real** (Entity Framework)
3. **Adicionar autenticação e autorização**
4. **Implementar CQRS** (Command Query Responsibility Segregation)
5. **Adicionar cache distribuído**
6. **Implementar Event Sourcing**

### Padrões Adicionais
- Mediator Pattern para desacoplamento
- Specification Pattern para consultas complexas
- Unit of Work para transações
- Saga Pattern para processos distribuídos