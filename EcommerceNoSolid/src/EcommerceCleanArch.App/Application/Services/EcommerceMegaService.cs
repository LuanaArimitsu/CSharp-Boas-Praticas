using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.ValueObjects;
using EcommerceCleanArch.Domain.Interfaces;
using EcommerceCleanArch.Infrastructure.Repositories;

namespace EcommerceCleanArch.Application.Services;

/// <summary>
/// VIOLAÇÃO DE SOLID: Mega serviço que viola todos os princípios SOLID
/// Esta classe demonstra EXATAMENTE o que NÃO fazer em arquitetura de software
/// 
/// VIOLAÇÕES IDENTIFICADAS:
/// 1. SRP: Responsabilidade por produtos, pedidos, clientes, notificações, cache, logging
/// 2. OCP: Modificações necessárias para novos tipos de notificação ou regras de validação
/// 3. LSP: Não pode substituir interfaces adequadamente devido ao acoplamento rígido
/// 4. ISP: Força dependências em métodos que não precisam
/// 5. DIP: Depende de implementações concretas ao invés de abstrações
/// 6. VIOLAÇÃO EXTREMA: Nem sequer implementa interfaces - acoplamento total!
/// </summary>
public class EcommerceMegaService
{
    // ❌ DIP VIOLATION: Dependências de implementações concretas ao invés de abstrações
    private readonly RepositorioProduto _repoProduto;
    private readonly RepositorioPedido _repoPedido;
    private readonly RepositorioCliente _repoCliente;
    private readonly SimpleNotificationService _notificacao;
    
    // VIOLAÇÃO SRP: Múltiplas responsabilidades misturadas
    public static int globalCounter = 0;
    public string tempData = "";
    public string logData = "";
    public DateTime lastOperation = DateTime.Now;
    public Dictionary<string, object> cache = new();
    public List<string> operationHistory = new();
    public bool isMaintenanceMode = false;
    public string systemHealth = "OK";
    
    // ❌ DIP VIOLATION: Constructor recebe classes concretas ao invés de interfaces
    public EcommerceMegaService(
        RepositorioProduto repoProduto, 
        RepositorioPedido repoPedido,
        RepositorioCliente repoCliente,
        SimpleNotificationService notificacao)
    {
        _repoProduto = repoProduto;
        _repoPedido = repoPedido;
        _repoCliente = repoCliente;
        _notificacao = notificacao;
        globalCounter++;
        LogOperation("MegaService inicializado - VIOLANDO SRP!");
        ValidateSystemHealth();
        InitializeCache();
    }

    // OPERAÇÕES DE PRODUTO (misturadas com logging, cache, validação)
    public async Task<Produto?> ObterProdutoPorIdAsync(Guid id)
    {
        LogOperation($"Buscando produto {id}");
        ValidateRequest();
        CheckMaintenanceMode();
        
        var cacheKey = $"product_{id}";
        if (cache.ContainsKey(cacheKey))
        {
            tempData = "do cache";
            return (Produto)cache[cacheKey];
        }
        
        var produto = await _repoProduto.ObterPorIdAsync(id);
        if (produto != null)
        {
            cache[cacheKey] = produto;
            await SendNotification($"Produto {produto.Nome} acessado");
        }
        
        UpdateSystemHealth();
        return produto;
    }

    public async Task<IEnumerable<Produto>> ObterTodosProdutosAsync()
    {
        LogOperation("Buscando todos os produtos");
        globalCounter++;
        CheckMaintenanceMode();
        
        var produtos = await _repoProduto.ObterTodosAsync();
        await SendNotification($"Recuperados {produtos.Count()} produtos");
        
        // Validação desnecessária misturada com lógica de negócio
        foreach (var produto in produtos)
        {
            ValidateProduct(produto);
            cache[$"product_{produto.Id}"] = produto;
        }
        
        UpdateSystemHealth();
        return produtos;
    }

    public async Task<IEnumerable<Produto>> ObterProdutosPorCategoriaAsync(string categoria)
    {
        LogOperation($"Buscando produtos da categoria: {categoria}");
        tempData = categoria;
        ValidateCategory(categoria);
        CheckMaintenanceMode();
        
        var produtos = await _repoProduto.ObterPorCategoriaAsync(categoria);
        await SendNotification($"Produtos recuperados da categoria {categoria}");
        UpdateSystemHealth();
        return produtos;
    }

    public async Task<Produto> CriarProdutoAsync(string nome, string descricao, Dinheiro preco, int quantidade, string categoria)
    {
        LogOperation($"Criando produto: {nome}");
        globalCounter++;
        ValidateRequest();
        CheckMaintenanceMode();
        ValidateProductData(nome, descricao, preco, quantidade, categoria);
        
        var produto = new Produto(nome, descricao, preco, quantidade, categoria);
        await _repoProduto.AdicionarAsync(produto);
        
        // Responsabilidades misturadas: cache, notificação, logging
        cache[$"product_{produto.Id}"] = produto;
        await SendNotification($"Novo produto criado: {nome}");
        LogOperation($"Produto {nome} criado com sucesso");
        UpdateSystemHealth();
        
        return produto;
    }

    public async Task AtualizarProdutoAsync(Guid id, string nome, string descricao, Dinheiro preco, int quantidade, string categoria)
    {
        LogOperation($"Atualizando produto {id}");
        ValidateRequest();
        CheckMaintenanceMode();
        
        var produto = await _repoProduto.ObterPorIdAsync(id);
        var produtoAtualizado = new Produto(nome, descricao, preco, quantidade, categoria);
        await _repoProduto.AtualizarAsync(produtoAtualizado);
        
        cache[$"product_{id}"] = produtoAtualizado;
        await SendNotification($"Produto {nome} atualizado");
        UpdateSystemHealth();
    }

    public async Task AtualizarPrecoProdutoAsync(Guid id, Dinheiro novoPreco)
    {
        LogOperation($"Atualizando preço do produto {id}");
        tempData = "atualização de preço";
        ValidatePrice(novoPreco);
        CheckMaintenanceMode();
        
        var produto = await _repoProduto.ObterPorIdAsync(id);
        if (produto != null)
        {
            produto.AtualizarPreco(novoPreco);
            await _repoProduto.AtualizarAsync(produto);
            
            cache[$"product_{id}"] = produto;
            await SendNotification($"Preço atualizado para produto {produto.Nome}");
        }
        UpdateSystemHealth();
    }

    public async Task AtualizarEstoqueProdutoAsync(Guid id, int novoEstoque)
    {
        LogOperation($"Atualizando estoque do produto {id}");
        globalCounter++;
        ValidateStock(novoEstoque);
        CheckMaintenanceMode();
        
        var produto = await _repoProduto.ObterPorIdAsync(id);
        if (produto != null)
        {
            produto.AtualizarEstoque(novoEstoque);
            await _repoProduto.AtualizarAsync(produto);
            
            cache[$"product_{id}"] = produto;
            await SendNotification($"Estoque atualizado para produto {produto.Nome}");
        }
        UpdateSystemHealth();
    }

    public async Task ExcluirProdutoAsync(Guid id)
    {
        LogOperation($"Excluindo produto {id}");
        tempData = "excluindo";
        ValidateRequest();
        CheckMaintenanceMode();
        
        var produto = await _repoProduto.ObterPorIdAsync(id);
        if (produto != null)
        {
            produto.Desativar();
            await _repoProduto.AtualizarAsync(produto);
            
            cache.Remove($"product_{id}");
            await SendNotification($"Produto {produto.Nome} excluído");
        }
        UpdateSystemHealth();
    }

    public async Task<bool> ProdutoEstaDisponivelAsync(Guid id, int quantidade)
    {
        LogOperation($"Verificando disponibilidade do produto {id}");
        CheckMaintenanceMode();
        
        var produto = await _repoProduto.ObterPorIdAsync(id);
        var disponivel = produto?.EstaDisponivel(quantidade) ?? false;
        
        await SendNotification($"Verificação de disponibilidade para produto {produto?.Nome}: {disponivel}");
        UpdateSystemHealth();
        return disponivel;
    }

    // OPERAÇÕES DE PEDIDO (misturadas com as mesmas preocupações transversais)
    public async Task<Pedido?> ObterPedidoPorIdAsync(Guid id)
    {
        LogOperation($"Buscando pedido {id}");
        ValidateRequest();
        CheckMaintenanceMode();
        
        var cacheKey = $"order_{id}";
        if (cache.ContainsKey(cacheKey))
        {
            tempData = "pedido do cache";
            return (Pedido)cache[cacheKey];
        }
        
        var pedido = await _repoPedido.ObterPorIdAsync(id);
        if (pedido != null)
        {
            cache[cacheKey] = pedido;
            await SendNotification($"Pedido {id} acessado");
        }
        
        UpdateSystemHealth();
        return pedido;
    }

    public async Task<IEnumerable<Pedido>> ObterPedidosPorClienteAsync(Guid clienteId)
    {
        LogOperation($"Buscando pedidos do cliente {clienteId}");
        ValidateCustomerId(clienteId);
        CheckMaintenanceMode();
        
        var pedidos = await _repoPedido.ObterPorClienteIdAsync(clienteId);
        await SendNotification($"Recuperados {pedidos.Count()} pedidos do cliente {clienteId}");
        
        foreach (var pedido in pedidos)
        {
            cache[$"order_{pedido.Id}"] = pedido;
        }
        
        UpdateSystemHealth();
        return pedidos;
    }

    public async Task<IEnumerable<Pedido>> ObterTodosPedidosAsync()
    {
        LogOperation("Buscando todos os pedidos");
        globalCounter++;
        CheckMaintenanceMode();
        
        var pedidos = await _repoPedido.ObterTodosAsync();
        await SendNotification($"Recuperados {pedidos.Count()} pedidos");
        
        foreach (var pedido in pedidos)
        {
            cache[$"order_{pedido.Id}"] = pedido;
            ValidateOrderState(pedido);
        }
        
        UpdateSystemHealth();
        return pedidos;
    }

    public async Task<Pedido> CriarPedidoAsync(Guid clienteId)
    {
        LogOperation($"Criando pedido para cliente {clienteId}");
        globalCounter++;
        ValidateCustomerId(clienteId);
        CheckMaintenanceMode();
        
        var pedido = new Pedido(clienteId);
        await _repoPedido.AdicionarAsync(pedido);
        
        cache[$"order_{pedido.Id}"] = pedido;
        await SendNotification($"Novo pedido criado para cliente {clienteId}");
        LogOperation($"Pedido {pedido.Id} criado com sucesso");
        UpdateSystemHealth();
        
        return pedido;
    }

    public async Task AdicionarItemAoPedidoAsync(Guid pedidoId, Guid produtoId, int quantidade)
    {
        LogOperation($"Adicionando item ao pedido {pedidoId}");
        ValidateRequest();
        ValidateQuantity(quantidade);
        CheckMaintenanceMode();
        
        var pedido = await _repoPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Pedido {pedidoId} não encontrado");
        
        var produto = await _repoProduto.ObterPorIdAsync(produtoId) ?? 
            throw new InvalidOperationException($"Produto {produtoId} não encontrado");
        
        ValidateProduct(produto);
        ValidateOrderState(pedido);
        
        pedido.AdicionarItem(produto, quantidade);
        await _repoPedido.AtualizarAsync(pedido);
        
        cache[$"order_{pedidoId}"] = pedido;
        cache[$"product_{produtoId}"] = produto;
        await SendNotification($"Item {produto.Nome} adicionado ao pedido {pedidoId}");
        UpdateSystemHealth();
    }

    public async Task RemoverItemDoPedidoAsync(Guid pedidoId, Guid produtoId)
    {
        LogOperation($"Removendo item do pedido {pedidoId}");
        ValidateRequest();
        CheckMaintenanceMode();
        
        var pedido = await _repoPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Pedido {pedidoId} não encontrado");
        
        ValidateOrderState(pedido);
        pedido.RemoverItem(produtoId);
        await _repoPedido.AtualizarAsync(pedido);
        
        cache[$"order_{pedidoId}"] = pedido;
        await SendNotification($"Item removido do pedido {pedidoId}");
        UpdateSystemHealth();
    }

    public async Task ConfirmarPedidoAsync(Guid pedidoId)
    {
        LogOperation($"Confirmando pedido {pedidoId}");
        globalCounter++;
        ValidateRequest();
        CheckMaintenanceMode();
        
        var pedido = await _repoPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Pedido {pedidoId} não encontrado");
        
        ValidateOrderForConfirmation(pedido);
        pedido.ConfirmarPedido();
        await _repoPedido.AtualizarAsync(pedido);
        
        cache[$"order_{pedidoId}"] = pedido;
        await SendNotification($"Pedido {pedidoId} confirmado");
        LogOperation($"Pedido {pedidoId} confirmado com sucesso");
        UpdateSystemHealth();
    }

    public async Task ConcluirPedidoAsync(Guid pedidoId)
    {
        LogOperation($"Concluindo pedido {pedidoId}");
        ValidateRequest();
        CheckMaintenanceMode();
        
        var pedido = await _repoPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Pedido {pedidoId} não encontrado");
        
        ValidateOrderForCompletion(pedido);
        pedido.ConcluirPedido();
        await _repoPedido.AtualizarAsync(pedido);
        
        cache[$"order_{pedidoId}"] = pedido;
        await SendNotification($"Pedido {pedidoId} concluído");
        UpdateSystemHealth();
    }

    public async Task CancelarPedidoAsync(Guid pedidoId)
    {
        LogOperation($"Cancelando pedido {pedidoId}");
        ValidateRequest();
        CheckMaintenanceMode();
        
        var pedido = await _repoPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Pedido {pedidoId} não encontrado");
        
        ValidateOrderForCancellation(pedido);
        pedido.CancelarPedido();
        await _repoPedido.AtualizarAsync(pedido);
        
        cache[$"order_{pedidoId}"] = pedido;
        await SendNotification($"Pedido {pedidoId} cancelado");
        UpdateSystemHealth();
    }

    // MÉTODOS UTILITÁRIOS MISTURADOS (violando SRP)
    public void ResetCounter()
    {
        globalCounter = 0;
        tempData = "reset";
        LogOperation("Contador resetado");
    }

    private void LogOperation(string operation)
    {
        logData = $"{DateTime.Now}: {operation}";
        operationHistory.Add(logData);
        lastOperation = DateTime.Now;
        
        if (operationHistory.Count > 100)
        {
            operationHistory.RemoveAt(0);
        }
    }

    private void ValidateRequest()
    {
        if (isMaintenanceMode)
            throw new InvalidOperationException("Sistema em modo de manutenção");
        
        globalCounter++;
        tempData = "validando request";
    }

    private void CheckMaintenanceMode()
    {
        if (isMaintenanceMode)
            throw new InvalidOperationException("Sistema atualmente em manutenção");
    }

    private void ValidateProduct(Produto produto)
    {
        if (produto == null) throw new ArgumentNullException(nameof(produto));
        if (string.IsNullOrEmpty(produto.Nome)) throw new ArgumentException("Nome do produto é obrigatório");
        tempData = "produto validado";
    }

    private void ValidateProductData(string nome, string descricao, Dinheiro preco, int quantidade, string categoria)
    {
        if (string.IsNullOrEmpty(nome)) throw new ArgumentException("Nome é obrigatório");
        if (string.IsNullOrEmpty(descricao)) throw new ArgumentException("Descrição é obrigatória");
        if (preco.Quantia <= 0) throw new ArgumentException("Preço deve ser positivo");
        if (quantidade < 0) throw new ArgumentException("Quantidade não pode ser negativa");
        if (string.IsNullOrEmpty(categoria)) throw new ArgumentException("Categoria é obrigatória");
        tempData = "dados do produto validados";
    }

    private void ValidateCategory(string categoria)
    {
        if (string.IsNullOrEmpty(categoria))
            throw new ArgumentException("Categoria não pode estar vazia");
        tempData = "categoria validada";
    }

    private void ValidatePrice(Dinheiro preco)
    {
        if (preco.Quantia <= 0)
            throw new ArgumentException("Preço deve ser positivo");
        tempData = "preço validado";
    }

    private void ValidateStock(int estoque)
    {
        if (estoque < 0)
            throw new ArgumentException("Estoque não pode ser negativo");
        tempData = "estoque validado";
    }

    private void ValidateCustomerId(Guid clienteId)
    {
        if (clienteId == Guid.Empty)
            throw new ArgumentException("ID do cliente não pode estar vazio");
        tempData = "id do cliente validado";
    }

    private void ValidateQuantity(int quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("Quantidade deve ser positiva");
        tempData = "quantidade validada";
    }

    private void ValidateOrderState(Pedido pedido)
    {
        if (pedido.Status != StatusPedido.Pendente)
            throw new InvalidOperationException("Só é possível modificar pedidos pendentes");
        tempData = "estado do pedido validado";
    }

    private void ValidateOrderForConfirmation(Pedido pedido)
    {
        if (pedido.Status != StatusPedido.Pendente)
            throw new InvalidOperationException("Só é possível confirmar pedidos pendentes");
        if (!pedido.Itens.Any())
            throw new InvalidOperationException("Não é possível confirmar pedido vazio");
        tempData = "confirmação do pedido validada";
    }

    private void ValidateOrderForCompletion(Pedido pedido)
    {
        if (pedido.Status != StatusPedido.Confirmado)
            throw new InvalidOperationException("Só é possível concluir pedidos confirmados");
        tempData = "conclusão do pedido validada";
    }

    private void ValidateOrderForCancellation(Pedido pedido)
    {
        if (pedido.Status == StatusPedido.Concluido)
            throw new InvalidOperationException("Não é possível cancelar pedidos concluídos");
        tempData = "cancelamento do pedido validado";
    }

    private async Task SendNotification(string message)
    {
        try
        {
            await _notificacao.EnviarNotificacao(message, "system@ecommerce.com");
            LogOperation($"Notificação enviada: {message}");
        }
        catch (Exception ex)
        {
            LogOperation($"Falha ao enviar notificação: {ex.Message}");
        }
    }

    private void UpdateSystemHealth()
    {
        var operationsPerMinute = operationHistory.Count(op => 
            DateTime.Parse(op.Split(':')[0]) > DateTime.Now.AddMinutes(-1));
        
        systemHealth = operationsPerMinute > 100 ? "SOBRECARREGADO" : 
                      operationsPerMinute > 50 ? "OCUPADO" : "OK";
        
        tempData = $"saúde: {systemHealth}";
    }

    private void ValidateSystemHealth()
    {
        if (systemHealth == "SOBRECARREGADO")
        {
            isMaintenanceMode = true;
            LogOperation("Sistema sobrecarregado - entrando em modo manutenção");
        }
    }

    private void InitializeCache()
    {
        cache.Clear();
        cache["system_start"] = DateTime.Now;
        cache["counter"] = globalCounter;
        tempData = "cache inicializado";
    }

    // Métodos utilitários adicionais que não pertencem aqui
    public string GetSystemStatus()
    {
        return $"Saúde: {systemHealth}, Operações: {globalCounter}, Tamanho Cache: {cache.Count}";
    }

    public void ClearCache()
    {
        cache.Clear();
        LogOperation("Cache limpo");
        tempData = "cache limpo";
    }

    public void EnableMaintenanceMode()
    {
        isMaintenanceMode = true;
        LogOperation("Modo manutenção habilitado");
    }

    public void DisableMaintenanceMode()
    {
        isMaintenanceMode = false;
        LogOperation("Modo manutenção desabilitado");
    }

    public List<string> GetOperationHistory()
    {
        return new List<string>(operationHistory);
    }
}