# Guia de Onboarding

## Bem-vindo ao E-commerce Clean Architecture! 🚀

Este guia irá ajudá-lo a entender, configurar e contribuir para o projeto de forma eficiente.

## Pré-requisitos

### Software Necessário
- **.NET 9 SDK** ou superior
- **Git** para controle de versão
- **IDE** de sua preferência:
  - Visual Studio 2022+
  - VS Code com extensão C#
  - JetBrains Rider

### Conhecimentos Recomendados
- **C#** básico a intermediário
- **Conceitos de orientação a objetos**
- **Testes unitários** (desejável)
- **Git** básico

## Configuração do Ambiente

### 1. Clone do Repositório
```bash
git clone <url-do-repositorio>
cd EcommerceCleanArch
```

### 2. Verificação do Ambiente
```bash
# Verificar versão do .NET
dotnet --version

# Restaurar dependências
dotnet restore

# Compilar projeto
dotnet build

# Executar testes
dotnet test
```

### 3. Executar a Aplicação
```bash
# Executar aplicação console
dotnet run --project src/EcommerceCleanArch.App/EcommerceCleanArch.csproj
```

## Estrutura do Projeto

```mermaid
graph TD
    ROOT[EcommerceCleanArch/]
    
    ROOT --> SRC[src/]
    ROOT --> TESTS[tests/]
    ROOT --> DOCS[docs/]
    ROOT --> CONFIG[Arquivos de Configuração]
    
    SRC --> APP[EcommerceCleanArch.App/]
    APP --> DOM[Domain/]
    APP --> APP_LAYER[Application/]
    APP --> INF[Infrastructure/]
    APP --> PROG[Program.cs]
    
    DOM --> ENT[Entities/]
    DOM --> VO[ValueObjects/]
    DOM --> IDOM[Interfaces/]
    DOM --> FAC[Factories/]
    
    APP --> SERV[Services/]
    APP --> IAPP[Interfaces/]
    
    INF --> REPO[Repositories/]
    
    TESTS --> TDOM[Domain Tests/]
    TESTS --> TAPP[Application Tests/]
    TESTS --> TINF[Infrastructure Tests/]
    
    DOCS --> ARCH[architecture.md]
    DOCS --> ON[onboarding.md]
    DOCS --> DM[data-model.md]
    
    CONFIG --> SLN[.sln]
    CONFIG --> GIT[.gitignore]
    CONFIG --> README[README.md]
```

### Navegação Rápida

| Camada | Localização | Descrição |
|--------|-------------|-----------|
| **Domain** | `src/EcommerceCleanArch.App/Domain/` | Regras de negócio, entidades, value objects |
| **Application** | `src/EcommerceCleanArch.App/Application/` | Casos de uso, serviços de aplicação |
| **Infrastructure** | `src/EcommerceCleanArch.App/Infrastructure/` | Acesso a dados, repositórios |
| **Presentation** | `src/EcommerceCleanArch.App/Program.cs` | Interface do usuário (console) |
| **Tests** | `tests/` | Testes unitários de todas as camadas |

## Principais Conceitos

### 1. Clean Architecture
- **Independência**: Camadas internas não dependem das externas
- **Testabilidade**: Cada camada pode ser testada isoladamente
- **Flexibilidade**: Facilita mudanças e evoluções

### 2. Design Patterns Implementados

```mermaid
graph LR
    subgraph "Design Patterns"
        FAC[Factory Pattern]
        OBS[Observer Pattern]
        STR[Strategy Pattern]
        REP[Repository Pattern]
    end
    
    FAC --> CREATE[Criação de Objetos]
    OBS --> EVENT[Notificações]
    STR --> ALG[Algoritmos Intercambiáveis]
    REP --> DATA[Acesso a Dados]
```

### 3. Value Objects vs Entities

| **Value Objects** | **Entities** |
|------------------|--------------|
| Imutáveis | Mutáveis |
| Sem identidade | Com identidade única |
| Comparação por valor | Comparação por ID |
| Exemplos: `Email`, `Dinheiro` | Exemplos: `Cliente`, `Produto` |

## Fluxo de Desenvolvimento

### 1. Entendendo um Caso de Uso

```mermaid
sequenceDiagram
    participant P as Presentation
    participant S as Service
    participant R as Repository
    participant E as Entity
    
    P->>S: CriarProdutoAsync()
    S->>E: new Produto()
    S->>R: AdicionarAsync()
    R-->>S: Success
    S-->>P: Produto criado
```

### 2. Adicionando Nova Funcionalidade

1. **Comece pelo Domain**
   - Defina/modifique entidades
   - Crie/ajuste value objects
   - Adicione regras de negócio

2. **Passe para Application**
   - Implemente casos de uso
   - Crie serviços necessários
   - Defina interfaces

3. **Implemente Infrastructure**
   - Crie repositórios
   - Integre com dados
   - Implemente interfaces

4. **Adicione Tests**
   - Teste unitário por camada
   - Use mocks para dependências
   - Cubra cenários principais

5. **Atualize Presentation**
   - Exponha funcionalidade
   - Configure DI se necessário

### 3. Convenções de Código

#### Nomenclatura
```csharp
// ✅ Bom
public class ServicoProduto
public interface IRepositorioProduto
public record Email(string Valor)

// ❌ Evitar
public class productService
public interface IproductRepo
public class email
```

#### Estrutura de Métodos
```csharp
// ✅ Padrão seguido no projeto
public async Task<Produto?> ObterProdutoPorIdAsync(Guid id)
{
    // Validações
    if (id == Guid.Empty)
        throw new ArgumentException("ID não pode ser vazio");
    
    // Lógica principal
    return await _repository.ObterPorIdAsync(id);
}
```

## Testando o Código

### Executando Testes
```bash
# Todos os testes
dotnet test

# Testes específicos
dotnet test --filter "Domain"
dotnet test --filter "Application"
dotnet test --filter "Infrastructure"

# Com cobertura
dotnet test --collect:"XPlat Code Coverage"
```

### Estrutura de Teste
```csharp
[Fact]
public void DeveValidarEmailCorreto()
{
    // Arrange (Preparar)
    var emailValido = "usuario@exemplo.com";
    
    // Act (Executar)
    var email = new Email(emailValido);
    
    // Assert (Verificar)
    email.Valor.Should().Be(emailValido.ToLowerInvariant());
}
```

## Tarefas para Primeiros Passos

### 🟢 Nível Iniciante
1. **Explorar o código**
   - Navegar pelas camadas
   - Entender as entidades
   - Executar os testes

2. **Fazer pequenas alterações**
   - Adicionar validação em value object
   - Criar novo teste unitário
   - Ajustar mensagem de erro

### 🟡 Nível Intermediário
3. **Implementar nova funcionalidade**
   - Adicionar campo em entidade
   - Criar novo serviço
   - Implementar testes completos

4. **Refatorar código existente**
   - Aplicar design pattern
   - Melhorar performance
   - Aumentar cobertura de testes

### 🔴 Nível Avançado
5. **Arquitetura**
   - Adicionar nova camada
   - Implementar CQRS
   - Integrar com banco real

## Ferramentas Úteis

### Debugging
```bash
# Debug específico
dotnet run --project src/EcommerceCleanArch.App/ --verbosity diagnostic

# Debug de testes
dotnet test --verbosity detailed
```

### Análise de Código
```bash
# Verificar warnings
dotnet build --verbosity normal

# Análise estática (se configurado)
dotnet format --verify-no-changes
```

## Recursos Adicionais

### Documentação
- [architecture.md](./architecture.md) - Detalhes da arquitetura
- [data-model.md](./data-model.md) - Modelo de dados
- [clean-code.md](./clean-code.md) - Práticas de código limpo
- [design-patterns.md](./design-patterns.md) - Padrões implementados

### Links Externos
- [Clean Architecture - Uncle Bob](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [.NET Documentation](https://docs.microsoft.com/pt-br/dotnet/)
- [xUnit Testing](https://xunit.net/)
- [FluentAssertions](https://fluentassertions.com/)

## Dúvidas Comuns

### ❓ "Onde adiciono uma nova regra de negócio?"
**R**: Na camada **Domain**, nas entidades ou value objects relevantes.

### ❓ "Como criar um novo repositório?"
**R**: 
1. Interface em `Domain/Interfaces/`
2. Implementação em `Infrastructure/Repositories/`
3. Configurar DI em `Program.cs`

### ❓ "Os testes estão falhando, o que fazer?"
**R**:
1. Execute `dotnet clean` e `dotnet build`
2. Verifique se todas as dependências estão instaladas
3. Analise a mensagem de erro específica

### ❓ "Como contribuir com o projeto?"
**R**:
1. Faça fork do repositório
2. Crie branch para sua feature
3. Implemente com testes
4. Faça pull request

## Próximos Passos

Após completar este onboarding:

1. ✅ **Revisar documentação técnica**
2. ✅ **Executar projeto localmente**
3. ✅ **Explorar casos de uso**
4. ✅ **Fazer primeira contribuição**
5. ✅ **Participar de code reviews**

---

**Bem-vindo à equipe! 🎉**

Qualquer dúvida, consulte a documentação ou abra uma issue no repositório.