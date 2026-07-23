# EcommerceBadCode - Exemplos de Código Intencionalmente Ruim

## 🚨 Aviso: Este é CÓDIGO RUIM por Design!

Este projeto contém exemplos de **código intencionalmente ruim** para fins educacionais. Ele demonstra code smells comuns, anti-padrões e violações dos princípios de código limpo que os desenvolvedores devem **evitar**.

## 📋 Visão Geral do Projeto

Este é o **primeiro estágio** na série de evolução da Arquitetura Limpa do E-commerce, mostrando o que **NÃO** fazer no desenvolvimento de software.

### 🎯 Propósito Educacional
- Demonstrar code smells e anti-padrões
- Mostrar violações dos princípios SOLID
- Ilustrar decisões de arquitetura ruins
- Criar motivação para o aprendizado de código limpo

### 🔍 O Que Você Encontrará Aqui

#### 🏗️ Problemas de Arquitetura
- **God Classes**: `EcommerceMegaService` de 567 linhas fazendo tudo
- **Acoplamento Forte**: Dependências hardcoded em todos os lugares
- **Responsabilidades Misturadas**: Classes únicas lidando com múltiplas preocupações

#### 💻 Problemas de Qualidade do Código
- **Formatação Ruim**: Espaçamento e estrutura inconsistentes
- **Nomes Sem Significado**: Variáveis como `x1`, `temp_val`, `DoSomething()`
- **Sem Validação**: Setters públicos sem verificações
- **Campos Temporários**: Variáveis não utilizadas desordenando o código

#### 🚫 Violações SOLID
- **Responsabilidade Única**: Classes fazendo muitas coisas
- **Aberto/Fechado**: Cadeias de if/else hardcoded que requerem modificação
- **Inversão de Dependência**: Instanciação direta de classes concretas

## 🏃‍♂️ Começando

### Pré-requisitos
- .NET 8.0 ou posterior
- Visual Studio 2022 ou VS Code

### Executando o Projeto
```bash
# Restaurar dependências
dotnet restore

# Compilar o projeto
dotnet build

# Executar a aplicação web
dotnet run --project src/EcommerceCleanArch.Web
```

### Executando Testes
```bash
# Executar todos os testes
dotnet test

# Nota: Testes são difíceis de escrever devido à arquitetura ruim!
```

## 📊 Análise SonarCloud

Este projeto está configurado para análise SonarCloud para demonstrar:
- **Code Smells**: Numerosas violações dos princípios de código limpo
- **Débito Técnico**: Alto custo de manutenção devido à estrutura ruim
- **Complexidade**: Alta complexidade ciclomática em god classes
- **Duplicação**: Padrões de código repetidos por todo o projeto

### Quality Gate Esperado: ❌ FALHA
Este projeto irá intencionalmente falhar nos quality gates para mostrar o impacto do código ruim.

## 📚 Exemplos Chave de Aprendizado

### 1. Exemplo de God Class
**Arquivo**: `src/EcommerceCleanArch.App/Application/Services/EcommerceMegaService.cs`
- 567 linhas de responsabilidades misturadas
- Lida com produtos, pedidos, clientes, notificações, logging, cache
- Impossível de testar ou manter

### 2. Exemplo de Acoplamento Forte
**Arquivo**: `src/EcommerceCleanArch.App/Application/Services/TightlyCoupledService.cs`
- Instanciação hardcoded de dependências
- Não pode ser mockado para testes
- Viola o Princípio da Inversão de Dependência

### 3. Design de Entidade Ruim
**Arquivo**: `src/EcommerceCleanArch.App/Domain/Entities/Product.cs`
- Setters públicos em todos os lugares
- Sem validação de entrada
- Campos temporários que não pertencem
- Formatação e nomenclatura ruins

## 🎓 Valor Educacional

### Para Ensino de Código Limpo
- Mostrar os pontos dolorosos do código ruim
- Demonstrar dificuldades de manutenção
- Destacar desafios de teste
- Criar motivação para melhoria

### Para Exercícios de Refatoração
- Usar como ponto de partida para refatoração
- Identificar code smells sistematicamente
- Praticar melhorias incrementais
- Medir métricas de melhoria

## 🔄 Série de Evolução

Este projeto faz parte de uma série de aprendizado:

1. **EcommerceBadCode** ← Você está aqui (Exemplos de código ruim)
2. **EcommerceNoSolid** → Código limpo sem princípios SOLID
3. **EcommerceNoDS** → Princípios SOLID sem design patterns  
4. **EcommerceCleanArch** → Arquitetura limpa completa

## 📖 Documentação

- **[SCRIPTS-GUIDELINES.md](./SCRIPTS-GUIDELINES.md)** - Exemplos detalhados e diretrizes de ensino
- **[Projeto Principal de Evolução](https://github.com/lleonardogr/EcommerceBoasPraticas)** - Série completa

## ⚠️ Notas Importantes

- **NÃO** use este código em produção
- **NÃO** siga estes padrões em projetos reais
- **FAÇA** uso disto para aprender o que evitar
- **FAÇA** comparação com as versões melhoradas

## 🤝 Contribuindo

Este projeto é para fins educacionais. O código ruim é intencional!
- Reporte problemas apenas se o código ruim não for ruim o suficiente
- Sugira anti-padrões adicionais para demonstrar
- Ajude a melhorar o valor educacional

## 📄 Licença

Este projeto está licenciado sob a Licença MIT - veja o arquivo [LICENSE](LICENSE) para detalhes.

## 🎯 Objetivos de Aprendizado

Após estudar este projeto, você deve ser capaz de:
- ✅ Identificar code smells comuns
- ✅ Reconhecer violações dos princípios SOLID
- ✅ Compreender os pontos dolorosos de arquitetura ruim
- ✅ Apreciar o valor dos princípios de código limpo
- ✅ Sentir-se motivado a aprender melhores práticas

---

**Lembre-se**: Este é código intencionalmente ruim para fins educacionais. Aprenda com ele, mas não o replique! 🚫