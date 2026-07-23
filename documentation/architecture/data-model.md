# Modelo de Dados

## Visão Geral

O modelo de dados do E-commerce Clean Architecture segue os princípios do **Domain-Driven Design (DDD)**, organizando as informações em **Entidades**, **Value Objects** e **Agregados** que refletem o domínio do negócio.

## Diagrama de Entidades

```mermaid
erDiagram
    CLIENTE {
        guid Id PK
        string Nome
        Email Email
        string Telefone
        string Endereco
        datetime CriadoEm
        bool EstaAtivo
    }
    
    PRODUTO {
        guid Id PK
        string Nome
        string Descricao
        decimal Preco_Quantia
        string Preco_Moeda
        int QuantidadeEstoque
        string Categoria
        datetime CriadoEm
        bool EstaAtivo
    }
    
    PEDIDO {
        guid Id PK
        guid ClienteId FK
        enum Status
        decimal ValorTotal_Quantia
        string ValorTotal_Moeda
        datetime CriadoEm
        datetime ConcluidoEm
    }
    
    ITEM_PEDIDO {
        guid Id PK
        guid PedidoId FK
        guid ProdutoId FK
        string NomeProduto
        decimal PrecoUnitario_Quantia
        string PrecoUnitario_Moeda
        int Quantidade
        decimal Subtotal_Quantia
        string Subtotal_Moeda
    }
    
    CLIENTE ||--o{ PEDIDO : "possui"
    PEDIDO ||--o{ ITEM_PEDIDO : "contém"
    PRODUTO ||--o{ ITEM_PEDIDO : "referencia"
```

## Value Objects

### Email
Representa um endereço de email válido com validação automática.

```mermaid
classDiagram
    class Email {
        +string Valor
        -ValidarEmail(string) string
        -EmailValido(string) bool
        +ToString() string
        +implicit operator string
        +implicit operator Email
    }
    
    note for Email "Value Object imutável\nValidação automática\nNormalização para lowercase"
```

**Características:**
- **Imutável**: Não pode ser alterado após criação
- **Validação**: Garante formato válido de email
- **Normalização**: Converte para lowercase automaticamente

```csharp
// Exemplo de uso
var email = new Email("USUARIO@EXEMPLO.COM");
Console.WriteLine(email.Valor); // "usuario@exemplo.com"

// Conversão implícita
string emailString = email; // "usuario@exemplo.com"
Email novoEmail = "test@test.com"; // Criação automática
```

### Dinheiro
Representa valores monetários com moeda e validações.

```mermaid
classDiagram
    class Dinheiro {
        +decimal Quantia
        +string Moeda
        -ValidarMoeda(string) string
        +operator +(Dinheiro, Dinheiro) Dinheiro
        +operator *(Dinheiro, int) Dinheiro
        +ToString() string
    }
    
    note for Dinheiro "Value Object para valores monetários\nValidação de moeda\nOperações matemáticas seguras"
```

**Características:**
- **Validação**: Quantia não pode ser negativa
- **Moeda**: Normalizada para maiúsculo (ex: "BRL", "USD")
- **Operações**: Soma e multiplicação com validações

```csharp
// Exemplo de uso
var preco1 = new Dinheiro(100.50m, "BRL");
var preco2 = new Dinheiro(50.25m, "BRL");

var total = preco1 + preco2; // 150.75 BRL
var dobrado = preco1 * 2;    // 201.00 BRL

// Erro: moedas diferentes
// var invalido = preco1 + new Dinheiro(100, "USD"); // Exception!
```

## Entidades

### Cliente
Representa um cliente do e-commerce.

```mermaid
classDiagram
    class Cliente {
        +Guid Id
        +string Nome
        +Email Email
        +string Telefone
        +string Endereco
        +DateTime CriadoEm
        +bool EstaAtivo
        
        +AtualizarEmail(Email) void
        +AtualizarEndereco(string) void
        +Desativar() void
        +Ativar() void
    }
    
    Cliente --> Email : uses
```

**Regras de Negócio:**
- Nome, telefone e endereço não podem ser nulos ou vazios
- Email deve ser válido
- Cliente pode ser ativado/desativado
- Histórico mantido através de `CriadoEm`

### Produto
Representa um produto disponível para venda.

```mermaid
classDiagram
    class Produto {
        +Guid Id
        +string Nome
        +string Descricao
        +Dinheiro Preco
        +int QuantidadeEstoque
        +string Categoria
        +DateTime CriadoEm
        +bool EstaAtivo
        
        +AtualizarPreco(Dinheiro) void
        +AtualizarEstoque(int) void
        +EstaDisponivel(int) bool
        +Desativar() void
        +Ativar() void
    }
    
    Produto --> Dinheiro : uses
```

**Regras de Negócio:**
- Nome, descrição e categoria obrigatórios
- Preço deve ser positivo
- Estoque não pode ser negativo
- Produto disponível = ativo + estoque suficiente

### Pedido (Agregado Raiz)
Representa um pedido com seus itens.

```mermaid
classDiagram
    class Pedido {
        +Guid Id
        +Guid ClienteId
        +List~ItemPedido~ Itens
        +StatusPedido Status
        +Dinheiro ValorTotal
        +DateTime CriadoEm
        +DateTime? ConcluidoEm
        
        +AdicionarItem(Produto, int) void
        +RemoverItem(Guid) void
        +ConfirmarPedido() void
        +ConcluirPedido() void
        +CancelarPedido() void
        -CalcularTotal() void
    }
    
    class ItemPedido {
        +Guid Id
        +Guid ProdutoId
        +string NomeProduto
        +Dinheiro PrecoUnitario
        +int Quantidade
        +Dinheiro Subtotal
        
        +AtualizarQuantidade(int) void
        -CalcularSubtotal() void
    }
    
    enum StatusPedido {
        Pendente
        Confirmado
        Concluido
        Cancelado
    }
    
    Pedido "1" --> "*" ItemPedido : contains
    Pedido --> StatusPedido : uses
    Pedido --> Dinheiro : uses
    ItemPedido --> Dinheiro : uses
```

**Regras de Negócio do Pedido:**
- Só pode confirmar pedido com itens
- Só pode concluir pedido confirmado
- Cancelamento válido apenas para pendentes
- Valor total calculado automaticamente

**Regras de Negócio do Item:**
- Quantidade deve ser positiva
- Subtotal calculado automaticamente
- Nome e preço capturados no momento da adição

## Fluxo de Estados

### Status do Pedido

```mermaid
stateDiagram-v2
    [*] --> Pendente : Criar Pedido
    
    Pendente --> Confirmado : ConfirmarPedido()
    Pendente --> Cancelado : CancelarPedido()
    
    Confirmado --> Concluido : ConcluirPedido()
    Confirmado --> Cancelado : CancelarPedido()
    
    Cancelado --> [*]
    Concluido --> [*]
    
    note right of Pendente : Permite adicionar/remover itens
    note right of Confirmado : Não permite alterações nos itens
    note right of Concluido : Estado final - processamento completo
    note right of Cancelado : Estado final - pedido cancelado
```

### Ciclo de Vida do Produto

```mermaid
stateDiagram-v2
    [*] --> Ativo : Criar Produto
    
    Ativo --> Inativo : Desativar()
    Inativo --> Ativo : Ativar()
    
    Ativo --> Disponível : EstoqueDisponível
    Ativo --> Indisponível : EstoqueZero
    
    Disponível --> Indisponível : EstoqueEsgotado
    Indisponível --> Disponível : ReporEstoque
    
    note right of Disponível : EstaAtivo = true && Estoque > 0
    note right of Indisponível : EstaAtivo = true && Estoque = 0
    note right of Inativo : EstaAtivo = false
```

## Agregados e Consistência

### Agregado Pedido
O **Pedido** é um agregado que mantém consistência entre pedido e seus itens.

```mermaid
graph TB
    subgraph "Agregado Pedido"
        P[Pedido - Raiz]
        I1[ItemPedido 1]
        I2[ItemPedido 2]
        I3[ItemPedido N...]
    end
    
    P --> I1
    P --> I2
    P --> I3
    
    subgraph "Regras de Consistência"
        R1[Valor Total = Soma dos Subtotais]
        R2[Não permitir itens sem estoque]
        R3[Histórico preservado nos itens]
    end
    
    P -.-> R1
    P -.-> R2
    P -.-> R3
```

**Garantias do Agregado:**
- ✅ Valor total sempre correto
- ✅ Itens sempre válidos
- ✅ Estados consistentes
- ✅ Operações atômicas

## Validações e Constraints

### Validações de Domínio

| Campo | Validação | Mensagem |
|-------|-----------|----------|
| `Email.Valor` | Formato válido | "Formato de email inválido" |
| `Dinheiro.Quantia` | >= 0 | "Quantia não pode ser negativa" |
| `Dinheiro.Moeda` | Não vazio | "Moeda não pode ser nula ou vazia" |
| `Cliente.Nome` | Não vazio | "Nome não pode ser nulo ou vazio" |
| `Produto.QuantidadeEstoque` | >= 0 | "Quantidade do estoque não pode ser negativa" |
| `ItemPedido.Quantidade` | > 0 | "Quantidade deve ser maior que zero" |

### Constraints de Negócio

```mermaid
graph TD
    subgraph "Constraints Cliente"
        C1[Email único por cliente]
        C2[Nome obrigatório]
        C3[Telefone obrigatório]
    end
    
    subgraph "Constraints Produto"
        P1[Nome único por categoria]
        P2[Preço sempre positivo]
        P3[Estoque não negativo]
    end
    
    subgraph "Constraints Pedido"
        PE1[Cliente deve existir]
        PE2[Itens devem ter estoque]
        PE3[Total sempre atualizado]
    end
```

## Evolução do Modelo

### Versionamento
- **v1.0**: Modelo atual implementado
- **v1.1**: Planejado - Endereço como Value Object
- **v2.0**: Planejado - Suporte a múltiplas moedas
- **v3.0**: Planejado - Histórico de preços

### Extensões Futuras

```mermaid
graph LR
    subgraph "Extensões Planejadas"
        A[Avaliações de Produtos]
        B[Carrinho de Compras]
        C[Cupons de Desconto]
        D[Categorias Hierárquicas]
        E[Fornecedores]
    end
    
    A --> PRODUTO[Produto]
    B --> CLIENTE[Cliente]
    C --> PEDIDO[Pedido]
    D --> PRODUTO
    E --> PRODUTO
```

## Considerações de Performance

### Índices Recomendados
```sql
-- Para queries frequentes
CREATE INDEX IX_Cliente_Email ON Cliente(Email);
CREATE INDEX IX_Produto_Categoria ON Produto(Categoria);
CREATE INDEX IX_Pedido_ClienteId ON Pedido(ClienteId);
CREATE INDEX IX_Pedido_Status ON Pedido(Status);
CREATE INDEX IX_ItemPedido_ProdutoId ON ItemPedido(ProdutoId);
```

### Otimizações de Consulta
- **Busca por categoria**: Índice em `Produto.Categoria`
- **Histórico do cliente**: Índice em `Pedido.ClienteId`
- **Relatórios por período**: Índice em `Pedido.CriadoEm`

---

Este modelo de dados fornece uma base sólida e extensível para o sistema de e-commerce, seguindo as melhores práticas de DDD e Clean Architecture.