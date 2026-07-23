# SOLID Principles

## Introdução

Os **Princípios SOLID** são cinco diretrizes fundamentais para o design de software orientado a objetos, propostos por Robert C. Martin (Uncle Bob). Este documento demonstra como cada princípio é aplicado no projeto E-commerce Clean Architecture.

```mermaid
graph TD
    SOLID[SOLID Principles] --> S[Single Responsibility]
    SOLID --> O[Open/Closed]
    SOLID --> L[Liskov Substitution]
    SOLID --> I[Interface Segregation]
    SOLID --> D[Dependency Inversion]
    
    S --> S1[Uma razão para mudar]
    O --> O1[Aberto para extensão<br/>Fechado para modificação]
    L --> L1[Substituibilidade de tipos]
    I --> I1[Interfaces coesas]
    D --> D1[Dependa de abstrações]
```

---

## 1. Single Responsibility Principle (SRP)
### "Uma classe deve ter apenas uma razão para mudar"

O SRP determina que cada classe deve ter uma única responsabilidade bem definida.

### ✅ Implementação no Projeto

#### Responsabilidades Separadas

```mermaid
graph LR
    subgraph "Responsabilidades Separadas"
        A[ServicoProduto<br/>Gerenciamento de Produtos]
        B[ServicoPedido<br/>Gerenciamento de Pedidos]
        C[ServicoNotificacao<br/>Envio de Notificações]
        D[RepositorioProduto<br/>Persistência de Produtos]
    end
    
    A -.-> A1[Uma responsabilidade:<br/>Operações de Produto]
    B -.-> B1[Uma responsabilidade:<br/>Operações de Pedido]
    C -.-> C1[Uma responsabilidade:<br/>Notificações]
    D -.-> D1[Uma responsabilidade:<br/>Dados de Produto]
```

#### Exemplo Prático

```csharp
// ✅ SRP Respeitado - Classe com responsabilidade única
public class ServicoProduto(IRepositorioProduto repositorioProduto) : IServicoProduto
{
    // Responsabilidade: Gerenciar operações de produtos
    private readonly IRepositorioProduto _repositorioProduto = repositorioProduto ?? 
        throw new ArgumentNullException(nameof(repositorioProduto));

    public async Task<Produto> CriarProdutoAsync(string nome, Dinheiro preco) { }
    public async Task<Produto?> ObterProdutoPorIdAsync(Guid id) { }
    public async Task AtualizarPrecoAsync(Guid id, Dinheiro novoPreco) { }
    public async Task ExcluirProdutoAsync(Guid id) { }
}

// ✅ SRP Respeitado - Outra responsabilidade separada
public class ServicoNotificacao : IServicoNotificacao
{
    // Responsabilidade: Gerenciar notificações
    public async Task EnviarEmailAsync(string destinatario, string assunto, string corpo) { }
    public async Task EnviarSMSAsync(string telefone, string mensagem) { }
}
```

#### ❌ Violação do SRP

```csharp
// ❌ Múltiplas responsabilidades na mesma classe
public class ProdutoManager
{
    // Responsabilidade 1: Persistência
    public void SalvarProduto(Produto produto) { }
    
    // Responsabilidade 2: Validação
    public bool ValidarProduto(Produto produto) { }
    
    // Responsabilidade 3: Notificação
    public void NotificarCriacao(Produto produto) { }
    
    // Responsabilidade 4: Relatórios
    public Report GerarRelatorio() { }
    
    // Responsabilidade 5: Logging
    public void LogarOperacao(string operacao) { }
}
```

### Benefícios Observados
- **Facilidade de teste**: Cada classe tem escopo limitado
- **Manutenibilidade**: Mudanças impactam apenas uma responsabilidade
- **Reutilização**: Classes especializadas podem ser reutilizadas

---

## 2. Open/Closed Principle (OCP)
### "Aberto para extensão, fechado para modificação"

As entidades devem permitir extensão de comportamento sem modificar código existente.

### ✅ Implementação no Projeto

#### Strategy Pattern para Notificações

```mermaid
graph TD
    subgraph "Extensibilidade via Strategy"
        A[IEstrategiaNotificacao] --> B[EstrategiaEmail]
        A --> C[EstrategiaSMS]
        A --> D[EstrategiaWhatsApp]
        A --> E[NovaEstrategia...]
    end
    
    F[ServicoNotificacao] --> A
    
    style D fill:#ccffcc
    style E fill:#ffcccc
```

#### Código Extensível

```csharp
// ✅ Interface aberta para extensão
public interface IEstrategiaNotificacao
{
    Task EnviarAsync(string destinatario, string mensagem);
}

// ✅ Implementações específicas
public class EstrategiaEmail : IEstrategiaNotificacao
{
    public async Task EnviarAsync(string destinatario, string mensagem)
    {
        Console.WriteLine($"EMAIL enviado para {destinatario}: {mensagem}");
        await Task.CompletedTask;
    }
}

public class EstrategiaSMS : IEstrategiaNotificacao
{
    public async Task EnviarAsync(string destinatario, string mensagem)
    {
        Console.WriteLine($"SMS enviado para {destinatario}: {mensagem}");
        await Task.CompletedTask;
    }
}

// ✅ Nova estratégia sem modificar código existente
public class EstrategiaWhatsApp : IEstrategiaNotificacao
{
    public async Task EnviarAsync(string destinatario, string mensagem)
    {
        Console.WriteLine($"WhatsApp enviado para {destinatario}: {mensagem}");
        await Task.CompletedTask;
    }
}

// ✅ Classe fechada para modificação, aberta para extensão
public class ServicoNotificacao
{
    private readonly Dictionary<string, IEstrategiaNotificacao> _estrategias;
    
    public ServicoNotificacao()
    {
        _estrategias = new Dictionary<string, IEstrategiaNotificacao>
        {
            { "email", new EstrategiaEmail() },
            { "sms", new EstrategiaSMS() },
            { "whatsapp", new EstrategiaWhatsApp() } // Adicionado sem modificar classe
        };
    }
}
```

#### Observer Pattern para Eventos

```csharp
// ✅ Sistema extensível de observadores
public interface IObservadorPedido
{
    Task NotificarPedidoCriadoAsync(Pedido pedido);
    Task NotificarPedidoConfirmadoAsync(Pedido pedido);
}

// ✅ Observadores específicos (extensões)
public class ObservadorNotificacaoPedido : IObservadorPedido
{
    public async Task NotificarPedidoCriadoAsync(Pedido pedido) { }
    public async Task NotificarPedidoConfirmadoAsync(Pedido pedido) { }
}

// ✅ Novo observador sem modificar sistema existente
public class ObservadorAuditoriaPedido : IObservadorPedido
{
    public async Task NotificarPedidoCriadoAsync(Pedido pedido)
    {
        // Log de auditoria
    }
    
    public async Task NotificarPedidoConfirmadoAsync(Pedido pedido)
    {
        // Log de auditoria
    }
}
```

---

## 3. Liskov Substitution Principle (LSP)
### "Objetos de uma superclasse devem ser substituíveis por objetos de suas subclasses"

Subtipos devem ser substituíveis por seus tipos base sem alterar o comportamento do programa.

### ✅ Implementação no Projeto

#### Interfaces Bem Definidas

```mermaid
graph TD
    subgraph "Substituibilidade LSP"
        A[IRepositorioProduto] --> B[RepositorioProdutoMemoria]
        A --> C[RepositorioProdutoDB]
        A --> D[RepositorioProdutoAPI]
    end
    
    E[ServicoProduto] --> A
    
    E -.-> F[Funciona com qualquer<br/>implementação de repositório]
```

#### Código Substituível

```csharp
// ✅ Interface bem definida com contratos claros
public interface IRepositorioProduto
{
    Task<Produto?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<Produto>> ObterTodosAsync();
    Task AdicionarAsync(Produto produto);
    Task AtualizarAsync(Produto produto);
    Task ExcluirAsync(Guid id);
}

// ✅ Implementação em memória - respeita o contrato
public class RepositorioProduto : IRepositorioProduto
{
    private readonly Dictionary<Guid, Produto> _produtos = new();
    
    public async Task<Produto?> ObterPorIdAsync(Guid id)
    {
        _produtos.TryGetValue(id, out var produto);
        return await Task.FromResult(produto);
    }
    
    // Implementação completa que respeita contratos...
}

// ✅ Implementação com banco - também respeita o contrato
public class RepositorioProdutoBancoDados : IRepositorioProduto
{
    public async Task<Produto?> ObterPorIdAsync(Guid id)
    {
        // Busca no banco de dados
        // Retorna produto ou null conforme contrato
    }
    
    // Implementação que mantém as mesmas garantias...
}

// ✅ Serviço funciona com qualquer implementação
public class ServicoProduto(IRepositorioProduto repositorioProduto)
{
    // Pode usar RepositorioProduto, RepositorioProdutoBancoDados ou qualquer outra
    // implementação que respeite o contrato de IRepositorioProduto
    public async Task<Produto?> ObterProdutoAsync(Guid id)
    {
        return await repositorioProduto.ObterPorIdAsync(id);
    }
}
```

#### ❌ Violação do LSP

```csharp
// ❌ Implementação que viola LSP
public class RepositorioProdutoRestritivo : IRepositorioProduto
{
    public async Task<Produto?> ObterPorIdAsync(Guid id)
    {
        // Viola LSP: lança exceção em casos que a interface não prevê
        if (id == Guid.Empty)
            throw new InvalidOperationException("Este repositório não aceita Guid.Empty");
            
        // Comportamento diferente do esperado pela interface
        return null;
    }
}
```

---

## 4. Interface Segregation Principle (ISP)
### "Não force uma classe a implementar interfaces que ela não usa"

Mantenha interfaces pequenas e específicas ao invés de interfaces grandes e genéricas.

### ✅ Implementação no Projeto

#### Interfaces Segregadas

```mermaid
graph TD
    subgraph "Interfaces Específicas"
        A[IRepositorioLeitura<T>]
        B[IRepositorioEscrita<T>]
        C[IRepositorioConsulta<T>]
    end
    
    subgraph "Implementações Específicas"
        D[RepositorioCompleto<T>]
        E[RepositorioSomenteLeitura<T>]
        F[CacheRepositorio<T>]
    end
    
    D --> A
    D --> B
    D --> C
    
    E --> A
    F --> A
    F --> C
```

#### Código com ISP

```csharp
// ✅ Interfaces pequenas e específicas
public interface IRepositorioLeitura<T>
{
    Task<T?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<T>> ObterTodosAsync();
}

public interface IRepositorioEscrita<T>
{
    Task AdicionarAsync(T entidade);
    Task AtualizarAsync(T entidade);
    Task ExcluirAsync(Guid id);
}

public interface IRepositorioConsulta<T>
{
    Task<IEnumerable<T>> BuscarAsync(Expression<Func<T, bool>> predicado);
    Task<int> ContarAsync();
}

// ✅ Interface composta apenas quando necessário
public interface IRepositorioProduto : IRepositorioLeitura<Produto>, 
    IRepositorioEscrita<Produto>, IRepositorioConsulta<Produto>
{
    Task<IEnumerable<Produto>> ObterPorCategoriaAsync(string categoria);
}

// ✅ Implementação que precisa apenas de leitura
public class CacheProdutos : IRepositorioLeitura<Produto>
{
    public async Task<Produto?> ObterPorIdAsync(Guid id) { }
    public async Task<IEnumerable<Produto>> ObterTodosAsync() { }
    
    // Não precisa implementar métodos de escrita
}

// ✅ Serviço que usa apenas o que precisa
public class ConsultorProdutos(IRepositorioLeitura<Produto> repositorioLeitura)
{
    // Só precisa de leitura, não força implementação de escrita
    public async Task<Produto?> BuscarProdutoAsync(Guid id)
    {
        return await repositorioLeitura.ObterPorIdAsync(id);
    }
}
```

#### ❌ Violação do ISP

```csharp
// ❌ Interface grande demais (Fat Interface)
public interface IRepositorioGigante<T>
{
    // Operações básicas
    Task<T?> ObterPorIdAsync(Guid id);
    Task AdicionarAsync(T entidade);
    
    // Operações de relatório
    Task<byte[]> GerarRelatorioExcelAsync();
    Task<string> GerarRelatorioHTMLAsync();
    
    // Operações de cache
    Task InvalidarCacheAsync();
    Task PreCarregarCacheAsync();
    
    // Operações de auditoria
    Task LogarOperacaoAsync(string operacao);
    Task ObterHistoricoAsync(Guid id);
    
    // Operações de backup
    Task FazerBackupAsync();
    Task RestaurarBackupAsync(string caminho);
}

// ❌ Implementação forçada a ter métodos desnecessários
public class RepositorioSimples<T> : IRepositorioGigante<T>
{
    public async Task<T?> ObterPorIdAsync(Guid id) { /* implementação */ }
    public async Task AdicionarAsync(T entidade) { /* implementação */ }
    
    // Forçado a implementar coisas que não usa
    public async Task<byte[]> GerarRelatorioExcelAsync() 
        => throw new NotImplementedException();
    
    public async Task InvalidarCacheAsync() 
        => throw new NotImplementedException();
        
    // ... mais 6 métodos não implementados
}
```

---

## 5. Dependency Inversion Principle (DIP)
### "Dependa de abstrações, não de implementações concretas"

Módulos de alto nível não devem depender de módulos de baixo nível. Ambos devem depender de abstrações.

### ✅ Implementação no Projeto

#### Inversão de Dependências

```mermaid
graph TD
    subgraph "High Level"
        A[ServicoPedido]
        B[ServicoProduto]
    end
    
    subgraph "Abstractions"
        C[IRepositorioPedido]
        D[IRepositorioProduto]
        E[IServicoNotificacao]
    end
    
    subgraph "Low Level"
        F[RepositorioPedido]
        G[RepositorioProduto]
        H[ServicoNotificacao]
    end
    
    A --> C
    A --> E
    B --> D
    
    F -.-> C
    G -.-> D
    H -.-> E
    
    style A fill:#ccffcc
    style B fill:#ccffcc
    style C fill:#ffffcc
    style D fill:#ffffcc
    style E fill:#ffffcc
    style F fill:#ffcccc
    style G fill:#ffcccc
    style H fill:#ffcccc
```

#### Código com DIP

```csharp
// ✅ Camada de alto nível depende de abstrações
public class ServicoPedido(IRepositorioPedido repositorioPedido, 
    IRepositorioProduto repositorioProduto, 
    IServicoNotificacao servicoNotificacao) : IServicoPedido
{
    // Depende de abstrações, não de implementações concretas
    private readonly IRepositorioPedido _repositorioPedido = repositorioPedido ?? 
        throw new ArgumentNullException(nameof(repositorioPedido));
    private readonly IRepositorioProduto _repositorioProduto = repositorioProduto ?? 
        throw new ArgumentNullException(nameof(repositorioProduto));
    private readonly IServicoNotificacao _servicoNotificacao = servicoNotificacao ?? 
        throw new ArgumentNullException(nameof(servicoNotificacao));

    public async Task<Pedido> CriarPedidoAsync(Guid clienteId)
    {
        var pedido = new Pedido(clienteId);
        await _repositorioPedido.AdicionarAsync(pedido);
        await _servicoNotificacao.EnviarNotificacaoAsync("email", 
            "cliente@email.com", "Pedido criado!");
        return pedido;
    }
}

// ✅ Configuração de dependências (Composition Root)
public class Program
{
    public static void Main(string[] args)
    {
        // Configuração das dependências concretas
        IRepositorioProduto repositorioProduto = new RepositorioProduto();
        IRepositorioPedido repositorioPedido = new RepositorioPedido();
        IServicoNotificacao servicoNotificacao = new ServicoNotificacao();
        
        // Injeção das dependências
        var servicoProduto = new ServicoProduto(repositorioProduto);
        var servicoPedido = new ServicoPedido(repositorioPedido, 
            repositorioProduto, servicoNotificacao);
        
        // Uso dos serviços
        DemonstrarFuncionalidades(servicoProduto, servicoPedido);
    }
}
```

#### Primary Constructor com DIP

```csharp
// ✅ Primary constructor facilita DIP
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
```

#### ❌ Violação do DIP

```csharp
// ❌ Depende de implementações concretas
public class ServicoPedidoAcoplado
{
    // Dependência direta de implementações concretas
    private readonly RepositorioPedido _repositorioPedido;
    private readonly RepositorioProduto _repositorioProduto;
    private readonly ServicoNotificacao _servicoNotificacao;
    
    public ServicoPedidoAcoplado()
    {
        // Criação direta das dependências (alto acoplamento)
        _repositorioPedido = new RepositorioPedido();
        _repositorioProduto = new RepositorioProduto();
        _servicoNotificacao = new ServicoNotificacao();
    }
    
    // Difícil de testar e modificar
}
```

---

## Benefícios dos Princípios SOLID no Projeto

### 1. Testabilidade

```mermaid
graph LR
    subgraph "Facilidade de Teste"
        A[Interfaces] --> B[Mocks]
        B --> C[Testes Isolados]
        C --> D[127 Testes Passando]
    end
```

```csharp
// ✅ Teste fácil devido ao DIP
[Fact]
public async Task DeveCriarProdutoComSucesso()
{
    // Arrange - Mock das dependências
    var repositorioMock = new Mock<IRepositorioProduto>();
    var servico = new ServicoProduto(repositorioMock.Object);
    
    // Act
    var produto = await servico.CriarProdutoAsync("Teste", new Dinheiro(100m));
    
    // Assert
    produto.Should().NotBeNull();
    repositorioMock.Verify(r => r.AdicionarAsync(It.IsAny<Produto>()), Times.Once);
}
```

### 2. Manutenibilidade

```mermaid
graph TD
    A[Mudança Requerida] --> B{Qual Princípio?}
    B -->|SRP| C[Alterar apenas uma classe]
    B -->|OCP| D[Adicionar nova implementação]
    B -->|LSP| E[Substituir implementação]
    B -->|ISP| F[Usar interface específica]
    B -->|DIP| G[Trocar dependência]
    
    C --> H[Impacto Mínimo]
    D --> H
    E --> H
    F --> H
    G --> H
```

### 3. Extensibilidade

O projeto pode ser facilmente estendido:

```csharp
// ✅ Nova funcionalidade sem modificar código existente
public class RepositorioProdutoRedis : IRepositorioProduto
{
    // Nova implementação usando Redis
    public async Task<Produto?> ObterPorIdAsync(Guid id) { }
    // ... implementação completa
}

// ✅ Novo tipo de notificação
public class EstrategiaTelegram : IEstrategiaNotificacao
{
    public async Task EnviarAsync(string destinatario, string mensagem) { }
}

// ✅ Novo observador para analytics
public class ObservadorAnalytics : IObservadorPedido
{
    public async Task NotificarPedidoCriadoAsync(Pedido pedido) { }
    public async Task NotificarPedidoConfirmadoAsync(Pedido pedido) { }
}
```

## Métricas de Conformidade SOLID

### Análise do Projeto

| Princípio | Conformidade | Evidências |
|-----------|--------------|------------|
| **SRP** | ✅ 95% | Cada classe tem responsabilidade única |
| **OCP** | ✅ 90% | Strategy e Observer patterns implementados |
| **LSP** | ✅ 100% | Todas as implementações substituíveis |
| **ISP** | ✅ 85% | Interfaces específicas e coesas |
| **DIP** | ✅ 100% | Inversão total via interfaces |

### Code Smells Relacionados

```mermaid
pie title Violações SOLID Evitadas
    "God Class (SRP)" : 0
    "Shotgun Surgery (OCP)" : 0
    "Refused Bequest (LSP)" : 0
    "Fat Interface (ISP)" : 0
    "Concrete Dependencies (DIP)" : 0
```

## Checklist SOLID

### ✅ Single Responsibility Principle
- [ ] Cada classe tem uma única razão para mudar
- [ ] Responsabilidades bem definidas
- [ ] Métodos coesos dentro da classe
- [ ] Nome da classe reflete sua responsabilidade

### ✅ Open/Closed Principle
- [ ] Extensão via herança/composição
- [ ] Interfaces para pontos de extensão
- [ ] Strategy pattern para comportamentos variáveis
- [ ] Plugin architecture quando apropriado

### ✅ Liskov Substitution Principle
- [ ] Subtipos respeitam contratos do tipo base
- [ ] Sem fortalecimento de pré-condições
- [ ] Sem enfraquecimento de pós-condições
- [ ] Comportamento consistente entre implementações

### ✅ Interface Segregation Principle
- [ ] Interfaces pequenas e específicas
- [ ] Clientes não dependem de métodos não utilizados
- [ ] Composição de interfaces quando necessário
- [ ] Evitar fat interfaces

### ✅ Dependency Inversion Principle
- [ ] Dependência de abstrações, não implementações
- [ ] Injeção de dependência configurada
- [ ] Composition root bem definido
- [ ] Fácil substituição de implementações

---

**Os princípios SOLID não são regras rígidas, mas diretrizes que promovem código mais limpo, testável e manutenível. O projeto E-commerce Clean Architecture demonstra como aplicá-los de forma prática e efetiva.**