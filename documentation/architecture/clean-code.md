# Clean Code - Código Limpo

## Introdução

Este documento explica as práticas de **Clean Code** (Código Limpo) implementadas no projeto E-commerce Clean Architecture, baseadas nos princípios de Robert C. Martin (Uncle Bob) e nas melhores práticas de desenvolvimento em C#.

## Princípios Fundamentais

### 1. Nomes Significativos

```mermaid
graph LR
    subgraph "Boas Práticas de Nomenclatura"
        A[Nomes Revelam Intenção]
        B[Evitar Desinformação]
        C[Distinções Significativas]
        D[Nomes Pronunciáveis]
        E[Nomes Pesquisáveis]
    end
    
    A --> GOOD[Código Legível]
    B --> GOOD
    C --> GOOD
    D --> GOOD
    E --> GOOD
```

#### ✅ Exemplos Corretos no Projeto

```csharp
// ✅ Nome revela intenção
public class ServicoProduto
public interface IRepositorioProduto
public record Email(string Valor)

// ✅ Métodos expressivos
public bool EstaDisponivel(int quantidadeSolicitada)
public void ConfirmarPedido()
public async Task<Produto?> ObterPorIdAsync(Guid id)

// ✅ Variáveis descritivas
var emailValido = "usuario@exemplo.com";
var produtoDisponivel = produto.EstaDisponivel(quantidade);
var pedidoConfirmado = pedido.Status == StatusPedido.Confirmado;
```

#### ❌ Exemplos a Evitar

```csharp
// ❌ Nomes genéricos
public class Manager
public class Helper
public class Util

// ❌ Abreviações desnecessárias
public class ProdSvc
public int qtd;
public string desc;

// ❌ Prefixos desnecessários
public interface IIRepositorioProduto // Duplo I
public class CProduto // Prefixo húngaro
```

### 2. Funções

#### Regras para Funções Limpas

```mermaid
graph TD
    F[Função Limpa] --> S[Pequena]
    F --> O[Uma Responsabilidade]
    F --> N[Nome Descritivo]
    F --> P[Poucos Parâmetros]
    F --> E[Sem Efeitos Colaterais]
    
    S --> S1["< 20 linhas"]
    O --> O1["Faz uma coisa bem"]
    N --> N1["Verbo + Substantivo"]
    P --> P1["Máximo 3 parâmetros"]
    E --> E1["Previsível"]
```

#### ✅ Implementações no Projeto

```csharp
// ✅ Função pequena e focada
public void Ativar() => EstaAtivo = true;

// ✅ Uma responsabilidade clara
public void CalcularTotal()
{
    var total = Itens.Sum(item => item.Subtotal.Quantia);
    ValorTotal = new Dinheiro(total, ValorTotal.Moeda);
}

// ✅ Nome descritivo e poucos parâmetros
public bool EstaDisponivel(int quantidadeSolicitada) => 
    EstaAtivo && QuantidadeEstoque >= quantidadeSolicitada;

// ✅ Expression body para funções simples
public void AtualizarPreco(Dinheiro novoPreco) => 
    Preco = novoPreco ?? throw new ArgumentNullException(nameof(novoPreco));
```

#### ❌ Problemas Comuns

```csharp
// ❌ Função muito longa
public void ProcessarPedidoCompleto(Pedido pedido)
{
    // 50+ linhas fazendo muitas coisas...
    // Validação, cálculo, persistência, notificação
}

// ❌ Muitos parâmetros
public void CriarProduto(string nome, string desc, decimal preco, 
    string moeda, int estoque, string categoria, bool ativo, 
    DateTime criado, Guid id, string fornecedor)

// ❌ Efeitos colaterais ocultos
public bool ValidarEmail(string email)
{
    // Além de validar, salva log no banco - efeito colateral!
    LogRepository.Save($"Email validado: {email}");
    return email.Contains("@");
}
```

### 3. Comentários

#### Filosofia: Código que se Explica

```mermaid
graph LR
    subgraph "Tipos de Comentários"
        G[Bons Comentários]
        R[Ruins Comentários]
    end
    
    G --> G1[Explicação de Intenção]
    G --> G2[Esclarecimento]
    G --> G3[Aviso de Consequências]
    
    R --> R1[Código Redundante]
    R --> R2[Comentários Obsoletos]
    R --> R3[Ruído]
```

#### ✅ Comentários Úteis

```csharp
// ✅ Explicação da regra de negócio
public void AdicionarItem(Produto produto, int quantidade)
{
    // Regra de negócio: não permitir adicionar produto indisponível
    // mesmo que tenha estoque, se estiver inativo
    if (!produto.EstaDisponivel(quantidade))
        throw new InvalidOperationException($"Produto {produto.Nome} não está disponível");
}

// ✅ Aviso sobre performance
public async Task<IEnumerable<Produto>> ObterTodosAsync()
{
    // ATENÇÃO: Esta operação pode retornar muitos registros
    // Considere usar paginação para grandes volumes
    return await _produtos.Values.ToListAsync();
}
```

#### ❌ Comentários Desnecessários

```csharp
// ❌ Comentário redundante
// Incrementa o contador
contador++;

// ❌ Comentário obsoleto
// TODO: Implementar validação de CPF (já implementado)
public void ValidarCliente(Cliente cliente) { }

// ❌ Comentário ruído
/// <summary>
/// Construtor da classe Produto
/// </summary>
/// <param name="nome">O nome do produto</param>
/// <param name="preco">O preço do produto</param>
public Produto(string nome, Dinheiro preco) { }
```

### 4. Formatação

#### Estrutura Vertical

```csharp
// ✅ Estrutura bem organizada
namespace EcommerceCleanArch.Domain.Entities;

public class Produto
{
    // 1. Propriedades públicas
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Nome { get; private set; }
    public Dinheiro Preco { get; private set; }
    
    // 2. Construtor
    public Produto(string nome, Dinheiro preco)
    {
        // Validações agrupadas
        ArgumentException.ThrowIfNullOrEmpty(nome, nameof(nome));
        ArgumentNullException.ThrowIfNull(preco, nameof(preco));
        
        // Atribuições
        Nome = nome;
        Preco = preco;
    }
    
    // 3. Métodos públicos
    public void AtualizarPreco(Dinheiro novoPreco) => 
        Preco = novoPreco ?? throw new ArgumentNullException(nameof(novoPreco));
    
    // 4. Métodos privados (se necessário)
    private void ValidarRegrasNegocio() { }
}
```

#### Estrutura Horizontal

```csharp
// ✅ Alinhamento e espaçamento consistente
var produto = new Produto("iPhone 14", new Dinheiro(4999.99m, "BRL"));
var cliente = new Cliente("João Silva", email, telefone, endereco);
var pedido  = new Pedido(cliente.Id);

// ✅ Quebras de linha em operações complexas
var produtoDisponivel = produto.EstaAtivo && 
                       produto.QuantidadeEstoque >= quantidade &&
                       produto.Categoria == categoriaDesejada;
```

## Padrões Específicos do C#

### 1. Records para Value Objects

```csharp
// ✅ Record conciso e imutável
public record Email(string Valor)
{
    public string Valor { get; } = ValidarEmail(Valor);
    
    private static string ValidarEmail(string email) => email switch
    {
        null or "" => throw new ArgumentException("Email não pode ser nulo"),
        var e when !EmailValido(e) => throw new ArgumentException("Email inválido"),
        _ => email.ToLowerInvariant()
    };
}
```

### 2. Primary Constructors

```csharp
// ✅ Primary constructor para reduzir boilerplate
public class ServicoProduto(IRepositorioProduto repositorioProduto) : IServicoProduto
{
    private readonly IRepositorioProduto _repositorioProduto = repositorioProduto ?? 
        throw new ArgumentNullException(nameof(repositorioProduto));
}
```

### 3. Pattern Matching

```csharp
// ✅ Pattern matching expresssivo
public string ObterStatusDescricao() => Status switch
{
    StatusPedido.Pendente => "Aguardando confirmação",
    StatusPedido.Confirmado => "Pedido confirmado",
    StatusPedido.Concluido => "Pedido concluído",
    StatusPedido.Cancelado => "Pedido cancelado",
    _ => throw new ArgumentOutOfRangeException()
};
```

### 4. Expression Body

```csharp
// ✅ Expression body para métodos simples
public void Ativar() => EstaAtivo = true;
public void Desativar() => EstaAtivo = false;
public bool TemEstoque() => QuantidadeEstoque > 0;
```

## Tratamento de Erros

### 1. Fail Fast

```csharp
// ✅ Validação no início
public void AdicionarItem(Produto produto, int quantidade)
{
    ArgumentNullException.ThrowIfNull(produto, nameof(produto));
    
    if (quantidade <= 0)
        throw new ArgumentException("Quantidade deve ser positiva", nameof(quantidade));
    
    if (!produto.EstaDisponivel(quantidade))
        throw new InvalidOperationException("Produto indisponível");
    
    // Lógica principal apenas se validações passaram
    var item = new ItemPedido(produto.Id, produto.Nome, produto.Preco, quantidade);
    Itens.Add(item);
}
```

### 2. Exceções Específicas

```csharp
// ✅ Exceções específicas para cada contexto
public void ConfirmarPedido()
{
    if (Itens.Count == 0)
        throw new InvalidOperationException("Não é possível confirmar pedido sem itens");
    
    if (Status != StatusPedido.Pendente)
        throw new InvalidOperationException($"Não é possível confirmar pedido com status {Status}");
    
    Status = StatusPedido.Confirmado;
}
```

## Testes Limpos

### 1. Estrutura AAA (Arrange, Act, Assert)

```csharp
[Fact]
public void DeveCalcularTotalCorretamente()
{
    // Arrange
    var produto = new Produto("Teste", new Dinheiro(100m));
    var pedido = new Pedido(Guid.NewGuid());
    
    // Act
    pedido.AdicionarItem(produto, 2);
    
    // Assert
    pedido.ValorTotal.Quantia.Should().Be(200m);
}
```

### 2. Nomes Descritivos nos Testes

```csharp
// ✅ Nome descreve o comportamento
[Fact]
public void DeveRejeitarEmailComFormatoInvalido()

[Theory]
[InlineData("@exemplo.com")]
[InlineData("usuario@")]
public void DeveRejeitarEmailInvalido(string emailInvalido)
```

## Code Smells Evitados

### 1. Métodos Longos

```csharp
// ❌ Método muito longo
public void ProcessarPedido()
{
    // 50+ linhas de código
    // Validação + cálculo + persistência + notificação
}

// ✅ Quebrado em métodos menores
public void ProcessarPedido()
{
    ValidarPedido();
    CalcularTotais();
    SalvarPedido();
    EnviarNotificacoes();
}
```

### 2. Classes God

```csharp
// ❌ Classe fazendo tudo
public class PedidoManager
{
    public void CriarPedido() { }
    public void ValidarCliente() { }
    public void CalcularFrete() { }
    public void ProcessarPagamento() { }
    public void EnviarEmail() { }
    // ... 20+ métodos
}

// ✅ Responsabilidades separadas
public class ServicoPedido { }
public class ValidadorCliente { }
public class CalculadorFrete { }
public class ProcessadorPagamento { }
public class ServicoNotificacao { }
```

### 3. Comentários Excessivos

```csharp
// ❌ Código que precisa de muitos comentários
public void Calculate()
{
    // Pega o valor A
    var a = GetValueA();
    // Pega o valor B
    var b = GetValueB();
    // Soma A e B
    var result = a + b;
    // Salva o resultado
    SaveResult(result);
}

// ✅ Código auto-explicativo
public void CalcularEPersistirTotal()
{
    var valorBase = ObterValorBase();
    var valorAdicional = ObterValorAdicional();
    var total = valorBase + valorAdicional;
    SalvarTotal(total);
}
```

## Métricas de Qualidade

### Complexidade Ciclomática
- **Meta**: ≤ 10 por método
- **Crítico**: > 15

### Cobertura de Testes
- **Meta**: ≥ 80%
- **Atual**: 100% (127 testes passando)

### Lines of Code (LOC)
- **Métodos**: ≤ 20 linhas
- **Classes**: ≤ 300 linhas
- **Arquivos**: ≤ 500 linhas

## Ferramentas Recomendadas

### Análise Estática
```bash
# Formatação automática
dotnet format

# Análise de código
dotnet build --verbosity normal

# SonarLint (IDE extension)
# Resharper (Visual Studio)
# CodeMaid (Visual Studio)
```

### Métricas
```bash
# Cobertura de testes
dotnet test --collect:"XPlat Code Coverage"

# Análise de complexidade
# Metrics.Net
# NDepend
```

## Checklist de Código Limpo

### ✅ Antes do Commit
- [ ] Nomes revelam intenção
- [ ] Funções pequenas (≤ 20 linhas)
- [ ] Uma responsabilidade por classe/método
- [ ] Comentários apenas quando necessário
- [ ] Testes passando
- [ ] Sem code smells óbvios
- [ ] Formatação consistente

### ✅ Code Review
- [ ] Código legível por outros
- [ ] Lógica clara e simples
- [ ] Sem duplicação desnecessária
- [ ] Tratamento adequado de erros
- [ ] Performance aceitável
- [ ] Segurança considerada

---

**Lembre-se**: Código limpo não é questão de seguir regras cegamente, mas de escrever código que seja fácil de entender, modificar e manter. O objetivo é sempre a **legibilidade** e **manutenibilidade**.