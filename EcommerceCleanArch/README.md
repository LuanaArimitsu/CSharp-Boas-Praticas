# E-commerce Clean Architecture

Projeto .NET demonstrando Clean Architecture, design patterns e boas práticas de código com **interface console** e **interface web Blazor Server**.

## Estrutura do Projeto

```
EcommerceCleanArch/
├── EcommerceCleanArch.sln       # Arquivo de solução
├── docs/                        # Documentação
│   ├── architecture.md         # Arquitetura do sistema
│   ├── blazor-architecture.md  # Arquitetura Blazor Server
│   ├── blazor-quickstart.md    # Guia rápido Blazor
│   ├── onboarding.md           # Guia de onboarding
│   ├── data-model.md           # Modelo de dados
│   ├── clean-code.md           # Práticas de código limpo
│   ├── refactoring.md          # Técnicas de refatoração
│   ├── solid-principles.md     # Princípios SOLID
│   └── design-patterns.md      # Padrões de projeto
├── src/                         # Código fonte
│   ├── EcommerceCleanArch.App/  # Projeto console (Clean Architecture Core)
│   │   ├── Domain/              # Camada de Domínio
│   │   │   ├── Entities/       # Entidades de negócio
│   │   │   ├── ValueObjects/   # Objetos de valor
│   │   │   ├── Interfaces/     # Contratos do domínio
│   │   │   └── Factories/      # Factories (Pattern)
│   │   ├── Application/        # Camada de Aplicação
│   │   │   ├── Services/       # Serviços de aplicação
│   │   │   └── Interfaces/     # Contratos da aplicação
│   │   ├── Infrastructure/     # Camada de Infraestrutura
│   │   │   └── Repositories/   # Implementação de repositórios
│   │   ├── Presentation/       # Camada de Apresentação (Console)
│   │   └── EcommerceCleanArch.csproj
│   └── EcommerceCleanArch.Web/  # Projeto Blazor Server
│       ├── Pages/              # Páginas Blazor (Produtos, Clientes, Pedidos)
│       ├── Shared/             # Componentes compartilhados
│       ├── wwwroot/            # Arquivos estáticos (CSS, JS, imagens)
│       ├── Program.cs          # Configuração e DI
│       └── EcommerceCleanArch.Web.csproj
└── tests/                      # Testes unitários
    └── EcommerceCleanArch.Tests/
        ├── Domain/             # Testes de domínio
        ├── Application/        # Testes de aplicação
        ├── Infrastructure/     # Testes de infraestrutura
        └── EcommerceCleanArch.Tests.csproj
```

## Características Técnicas

### Clean Architecture
- **Separação de responsabilidades** em 4 camadas distintas
- **Inversão de dependência** entre as camadas
- **Regras de negócio isoladas** no domínio

### Design Patterns Implementados
- **Factory Pattern**: `FabricaProduto` e `FabricaCliente`
- **Observer Pattern**: `IObservadorPedido` para notificações
- **Strategy Pattern**: `EstrategiaNotificacao` para diferentes tipos de notificação

### Recursos Modernos do .NET
- **Primary Constructors**: Classes de serviços e value objects
- **Expression Body Methods**: Métodos simples
- **Pattern Matching**: Switch expressions com guard clauses
- **Collection Expressions**: Inicialização de coleções
- **is not null pattern**: Verificações de nulidade
- **Null-conditional operators**: Validações com throw expressions

### Testes Unitários
- **127 testes** cobrindo todas as camadas
- **xUnit** como framework de testes
- **FluentAssertions** para sintaxe expressiva
- **Moq** para mock objects
- **Padrão AAA** (Arrange, Act, Assert)

## Como Executar

### 🖥️ Aplicação Console

#### Compilar o projeto:
```bash
# Compilar toda a solução
dotnet build

# Ou compilar projeto específico
dotnet build src/EcommerceCleanArch.App/EcommerceCleanArch.csproj
```

#### Executar a aplicação console:
```bash
dotnet run --project src/EcommerceCleanArch.App/EcommerceCleanArch.csproj
```

### 🔥 Aplicação Blazor Server

#### Executar aplicação web:
```bash
# Navegar para o projeto web
cd src/EcommerceCleanArch.Web

# Executar aplicação Blazor
dotnet run

# Acessar no navegador:
# https://localhost:5001 ou http://localhost:5000
```

#### Funcionalidades da interface web:
- ✅ **Dashboard** com métricas em tempo real
- ✅ **Gestão de Produtos** - CRUD completo com validação
- ✅ **Gestão de Clientes** - Cadastro com tipos (PF/PJ)
- ✅ **Gestão de Pedidos** - Criação e controle de status
- ✅ **Interface responsiva** com Bootstrap 5
- ✅ **Validação de formulários** em tempo real
- ✅ **Integração completa** com Clean Architecture

### Executar os testes:
```bash
# Executar todos os testes
dotnet test

# Ou projeto específico
dotnet test tests/EcommerceCleanArch.Tests/EcommerceCleanArch.Tests.csproj
```

## Documentação Completa

### 📚 Documentação Técnica
- **[🏗️ Architecture](docs/architecture.md)** - Detalhes da Clean Architecture e diagramas
- **[🔥 Blazor Architecture](docs/blazor-architecture.md)** - Arquitetura e implementação Blazor Server
- **[🚀 Blazor Quickstart](docs/blazor-quickstart.md)** - Guia rápido para executar a aplicação web
- **[📋 Onboarding](docs/onboarding.md)** - Guia para novos desenvolvedores  
- **[📊 Data Model](docs/data-model.md)** - Modelo de dados e diagramas ER

### 📖 Guias de Boas Práticas
- **[✨ Clean Code](docs/clean-code.md)** - Princípios de código limpo aplicados
- **[🔄 Refactoring](docs/refactoring.md)** - Técnicas de refatoração com exemplos
- **[🏛️ SOLID Principles](docs/solid-principles.md)** - Aplicação detalhada dos princípios SOLID
- **[🎯 Design Patterns](docs/design-patterns.md)** - Padrões de projeto implementados

## 🌟 Branches Educacionais

Este projeto possui duas branches principais para diferentes propósitos educacionais:

### 🎯 Branch `main` - Código Limpo
**Código com boas práticas aplicadas**
- ✅ Clean Code e SOLID principles
- ✅ Clean Architecture bem estruturada
- ✅ Design Patterns corretamente implementados
- ✅ Código moderno com .NET 9
- ✅ **Interface Console** - Demonstração via terminal
- ✅ **Interface Web Blazor Server** - Dashboard e CRUD completo
- ✅ 127 testes unitários passando
- ✅ Documentação completa

### 🚨 Branch `bad-code` - Exercício de Refatoração
**Código com práticas ruins intencionais para exercícios**

```bash
# Para acessar a branch com código ruim:
git checkout bad-code
```

**Problemas introduzidos intencionalmente:**
- ❌ Violações dos princípios SOLID
- ❌ Campos públicos (quebra encapsulamento)
- ❌ Métodos gigantes e god classes
- ❌ Duplicação de código
- ❌ Lógica de negócio misturada com infraestrutura
- ❌ Hardcoded values e configurações
- ❌ Code smells diversos

**📋 Como usar:**
1. `git checkout bad-code`
2. Leia [`docs/bad-code-practices.md`](docs/bad-code-practices.md)
3. Refatore o código para ficar igual ao `main`
4. Compare com `git diff main` para validar

## Propósito Educacional

Este projeto foi desenvolvido para demonstrar:

- ✅ **Clean Code vs Bad Code**: Comparação direta entre boas e más práticas
- ✅ **SOLID Principles**: Aplicação e violação dos princípios
- ✅ **Clean Architecture**: Estrutura correta vs mistura de responsabilidades
- ✅ **Design Patterns**: Implementação adequada vs anti-patterns
- ✅ **Refactoring**: Exercícios práticos de melhoria de código
- ✅ **Modern C#**: Recursos modernos vs código legado
- ✅ **Test-Driven Development**: Importância dos testes para refatoração segura

**Ideal para:**
- Cursos de boas práticas de desenvolvimento
- Workshops de refatoração
- Treinamentos de arquitetura de software
- Exercícios de code review
- Demonstrações de clean code vs legacy code