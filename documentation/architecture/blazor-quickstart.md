# 🚀 Blazor Server - Guia de Início Rápido

## 📋 Pré-requisitos

Antes de executar a aplicação Blazor, certifique-se de ter:

- **.NET 8.0 SDK** ou superior instalado
- **Visual Studio 2022** ou **VS Code** com extensão C#
- **Git** para versionamento de código

### Verificar Instalação

```bash
# Verificar versão do .NET
dotnet --version

# Deve retornar 8.0.x ou superior
```

## 🏃‍♂️ Execução Rápida

### 1. Navegar para o Projeto

```bash
cd src/EcommerceCleanArch.Web
```

### 2. Restaurar Dependências

```bash
dotnet restore
```

### 3. Executar Aplicação

```bash
dotnet run
```

### 4. Acessar no Navegador

Abra seu navegador e acesse:
- **HTTPS**: `https://localhost:5001`
- **HTTP**: `http://localhost:5000`

## 🖥️ Navegação na Aplicação

### Dashboard Principal (`/`)

- **Visão Geral**: Métricas do sistema
- **Cards Informativos**: Contadores de produtos, clientes e pedidos
- **Navegação Rápida**: Links diretos para cada módulo
- **Arquitetura**: Informações sobre Clean Architecture

### Gestão de Produtos (`/produtos`)

**Funcionalidades Disponíveis:**

1. **Visualizar Produtos**
   - Lista em formato de cards responsivos
   - Informações: nome, descrição, preço, estoque, categoria
   - Status visual (ativo/inativo)

2. **Criar Novo Produto**
   - Clique em "Novo Produto"
   - Preencha: nome, descrição, categoria, preço, estoque
   - Categorias disponíveis: Eletrônicos, Roupas, Livros, Casa, Esportes

3. **Editar Produto**
   - Clique em "Editar" no card do produto
   - Modifique os campos desejados
   - Clique em "Atualizar Produto"

4. **Gerenciar Estoque**
   - Clique em "Estoque" no card do produto
   - Digite a nova quantidade
   - Confirme a atualização

5. **Ativar/Desativar Produto**
   - Clique em "Ativar" ou "Desativar"
   - Status é atualizado imediatamente

### Gestão de Clientes (`/clientes`)

**Funcionalidades Disponíveis:**

1. **Visualizar Clientes**
   - Lista tabular responsiva
   - Informações: nome, email, telefone, endereço, status

2. **Criar Novo Cliente**
   - Clique em "Novo Cliente"
   - Preencha todos os campos obrigatórios
   - Escolha entre Pessoa Física ou Jurídica
   - Email será validado automaticamente

3. **Editar Cliente**
   - Clique no ícone de edição
   - Modifique os campos necessários
   - Confirme as alterações

4. **Ativar/Desativar Cliente**
   - Clique no ícone de status
   - Cliente será ativado ou desativado

### Gestão de Pedidos (`/pedidos`)

**Funcionalidades Disponíveis:**

1. **Visualizar Pedidos**
   - Cards com informações detalhadas
   - Status colorido: Pendente (amarelo), Confirmado (azul), Concluído (verde), Cancelado (vermelho)
   - Valor total e lista de itens

2. **Criar Novo Pedido**
   - Clique em "Novo Pedido"
   - Selecione um cliente ativo
   - Adicione produtos:
     - Escolha o produto
     - Defina a quantidade
     - Clique em "Add"
   - O total é calculado automaticamente
   - Confirme a criação

3. **Gerenciar Status do Pedido**
   - **Pendente → Confirmado**: Clique em "Confirmar"
   - **Confirmado → Concluído**: Clique em "Concluir"
   - **Cancelar**: Disponível para pedidos Pendentes e Confirmados

4. **Visualizar Detalhes**
   - Clique em "Ver" para detalhes completos
   - Informações do cliente, itens e histórico

## 🎯 Dados de Exemplo

### Ao iniciar a aplicação, você pode criar dados de teste:

**Produtos Sugeridos:**
```
1. iPhone 14 - Eletrônicos - R$ 4.999,99 - Estoque: 10
2. Notebook Dell - Eletrônicos - R$ 2.999,99 - Estoque: 5
3. Camiseta Tech - Roupas - R$ 49,90 - Estoque: 25
4. Clean Code (Livro) - Livros - R$ 89,90 - Estoque: 20
```

**Clientes Sugeridos:**
```
1. João Silva - joao@exemplo.com - (11) 99999-9999
2. Maria Santos - maria@exemplo.com - (11) 88888-8888
3. Tech Corp LTDA - contato@techcorp.com - (11) 77777-7777
```

**Fluxo de Pedido Completo:**
1. Criar produtos (se ainda não existirem)
2. Criar clientes (se ainda não existirem)
3. Criar novo pedido
4. Adicionar itens ao pedido
5. Confirmar pedido
6. Concluir pedido

## 🔧 Comandos Úteis

### Desenvolvimento

```bash
# Executar com hot reload
dotnet watch run

# Executar em modo de desenvolvimento com logs detalhados
dotnet run --verbosity detailed

# Limpar e recompilar
dotnet clean && dotnet build
```

### Build para Produção

```bash
# Build otimizado
dotnet build --configuration Release

# Publicar aplicação
dotnet publish --configuration Release --output ./publish

# Executar versão publicada
dotnet ./publish/EcommerceCleanArch.Web.dll
```

### Verificar Dependências

```bash
# Listar pacotes instalados
dotnet list package

# Verificar atualizações disponíveis
dotnet list package --outdated
```

## 🐛 Solução de Problemas

### Erro de Porta em Uso

```bash
# Se a porta 5001 estiver em uso, especifique outra:
dotnet run --urls "https://localhost:7001;http://localhost:7000"
```

### Problemas de Certificado HTTPS

```bash
# Confiar no certificado de desenvolvimento
dotnet dev-certs https --trust
```

### Erro de Dependências

```bash
# Limpar cache do NuGet
dotnet nuget locals all --clear

# Restaurar dependências
dotnet restore --force
```

### Performance Lenta

1. **Verificar modo de execução**:
   ```bash
   # Executar em modo Release para melhor performance
   dotnet run --configuration Release
   ```

2. **Verificar console do navegador**:
   - Abra F12 → Console
   - Verifique erros JavaScript
   - Monitore requisições de rede

3. **Verificar logs da aplicação**:
   - Logs são exibidos no terminal
   - Procure por exceções ou warnings

## 📊 Monitoramento

### Logs de Aplicação

A aplicação gera logs no console durante execução:

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

### Métricas de Performance

No navegador (F12 → Network), monitore:
- **Tempo de carregamento inicial**: < 2 segundos
- **Tamanho dos recursos**: CSS ~100KB, JS ~300KB
- **Requisições SignalR**: Devem conectar sem erros

### Memory Usage

```bash
# Monitorar uso de memória (Linux/macOS)
dotnet-counters monitor --process-id <PID> Microsoft.AspNetCore.Hosting

# Ou usar ferramentas do sistema
top -p <PID>      # Linux
Activity Monitor  # macOS
Task Manager     # Windows
```

## 🎓 Próximos Passos

### Explorar o Código

1. **Examine as páginas Razor** em `/Pages/`
2. **Entenda a injeção de dependências** em `Program.cs`
3. **Analise os modelos de validação** em cada componente
4. **Veja a integração com serviços** através dos `@inject`

### Personalizações Possíveis

1. **Adicionar novos campos** aos formulários
2. **Criar novas páginas** seguindo o padrão existente
3. **Customizar estilos** em `/wwwroot/css/`
4. **Implementar filtros** nas listagens
5. **Adicionar paginação** para grandes volumes de dados

### Experimentar Funcionalidades

1. **Teste validações** com dados inválidos
2. **Simule erros** para ver tratamento de exceções
3. **Use em dispositivos móveis** para testar responsividade
4. **Teste performance** com muitos dados

## 💡 Dicas de Uso

### Atalhos de Teclado

- **F5**: Refresh da página
- **Ctrl+F5**: Hard refresh (limpa cache)
- **F12**: Abrir Developer Tools
- **Ctrl+Shift+I**: Inspetor de elementos

### Navegação Eficiente

- Use o **menu lateral** para navegação rápida
- **Cards do dashboard** levam diretamente aos módulos
- **Breadcrumbs** ajudam na orientação
- **Modais** mantém contexto na navegação

### Validação de Dados

- **Campos obrigatórios** são marcados com `*`
- **Validação em tempo real** ao sair do campo
- **Mensagens de erro** aparecem em vermelho
- **Botões são desabilitados** até validação passar

### Feedback Visual

- **Spinners** indicam carregamento
- **Badges coloridos** mostram status
- **Botões mudam de cor** baseado na ação
- **Cards destacam** informações importantes

Aproveite a aplicação e explore todos os recursos implementados! 🚀