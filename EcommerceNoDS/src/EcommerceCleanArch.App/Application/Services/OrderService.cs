using EcommerceCleanArch.Application.Interfaces;
using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Application.Services;

/// <summary>
/// Serviço de pedidos seguindo SRP - apenas responsabilidade de pedidos
/// Implementação limpa para substituir EcommerceMegaService
/// </summary>
public class OrderService : IOrderService
{
    private readonly IRepositorioPedido _orderRepository;
    private readonly IRepositorioProduto _productRepository;
    private readonly IServicoNotificacao _notificationService;

    public OrderService(
        IRepositorioPedido orderRepository,
        IRepositorioProduto productRepository,
        IServicoNotificacao notificationService)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _notificationService = notificationService;
    }

    public async Task<Pedido?> ObterPedidoPorIdAsync(Guid id)
    {
        var pedido = await _orderRepository.ObterPorIdAsync(id);
        
        if (pedido != null)
        {
            await _notificationService.EnviarNotificacao(
                $"Pedido {id} foi consultado", 
                "system@ecommerce.com"
            );
        }

        return pedido;
    }

    public async Task<IEnumerable<Pedido>> ObterPedidosPorClienteAsync(Guid clienteId)
    {
        var pedidos = await _orderRepository.ObterPorClienteIdAsync(clienteId);
        
        await _notificationService.EnviarNotificacao(
            $"Consulta de pedidos do cliente {clienteId}: {pedidos.Count()} pedidos encontrados", 
            "system@ecommerce.com"
        );

        return pedidos;
    }

    public async Task<IEnumerable<Pedido>> ObterTodosPedidosAsync()
    {
        var pedidos = await _orderRepository.ObterTodosAsync();
        
        await _notificationService.EnviarNotificacao(
            $"Consulta geral: {pedidos.Count()} pedidos encontrados", 
            "system@ecommerce.com"
        );

        return pedidos;
    }

    public async Task<Pedido> CriarPedidoAsync(Guid clienteId)
    {
        var pedido = new Pedido(clienteId);

        await _orderRepository.AdicionarAsync(pedido);
        
        await _notificationService.EnviarNotificacao(
            $"Novo pedido {pedido.Id} criado para cliente {clienteId}", 
            "system@ecommerce.com"
        );

        return pedido;
    }

    public async Task AdicionarItemAoPedidoAsync(Guid pedidoId, Guid produtoId, int quantidade)
    {
        var pedido = await _orderRepository.ObterPorIdAsync(pedidoId);
        if (pedido == null)
            throw new InvalidOperationException($"Pedido {pedidoId} não encontrado");

        var produto = await _productRepository.ObterPorIdAsync(produtoId);
        if (produto == null)
            throw new InvalidOperationException($"Produto {produtoId} não encontrado");

        // Usa o método da entidade que já faz as validações
        pedido.AdicionarItem(produto, quantidade);

        await _orderRepository.AtualizarAsync(pedido);
        
        await _notificationService.EnviarNotificacao(
            $"Item {produto.Nome} (x{quantidade}) adicionado ao pedido {pedidoId}", 
            "system@ecommerce.com"
        );
    }

    public async Task RemoverItemDoPedidoAsync(Guid pedidoId, Guid produtoId)
    {
        var pedido = await _orderRepository.ObterPorIdAsync(pedidoId);
        if (pedido == null)
            throw new InvalidOperationException($"Pedido {pedidoId} não encontrado");

        var item = pedido.Itens.FirstOrDefault(i => i.ProdutoId == produtoId);
        if (item == null)
            throw new InvalidOperationException($"Item do produto {produtoId} não encontrado no pedido");

        // Usa o método da entidade
        pedido.RemoverItem(produtoId);

        await _orderRepository.AtualizarAsync(pedido);
        
        await _notificationService.EnviarNotificacao(
            $"Item {item.NomeProduto} removido do pedido {pedidoId}", 
            "system@ecommerce.com"
        );
    }

    public async Task ConfirmarPedidoAsync(Guid pedidoId)
    {
        var pedido = await _orderRepository.ObterPorIdAsync(pedidoId);
        if (pedido == null)
            throw new InvalidOperationException($"Pedido {pedidoId} não encontrado");

        // Usa o método da entidade que já faz as validações
        pedido.ConfirmarPedido();

        await _orderRepository.AtualizarAsync(pedido);
        
        await _notificationService.EnviarNotificacao(
            $"Pedido {pedidoId} confirmado com valor total de {pedido.ValorTotal}", 
            "system@ecommerce.com"
        );
    }

    public async Task ConcluirPedidoAsync(Guid pedidoId)
    {
        var pedido = await _orderRepository.ObterPorIdAsync(pedidoId);
        if (pedido == null)
            throw new InvalidOperationException($"Pedido {pedidoId} não encontrado");

        // Usa o método da entidade que já faz as validações
        pedido.ConcluirPedido();

        await _orderRepository.AtualizarAsync(pedido);
        
        await _notificationService.EnviarNotificacao(
            $"Pedido {pedidoId} concluído com sucesso", 
            "system@ecommerce.com"
        );
    }

    public async Task CancelarPedidoAsync(Guid pedidoId)
    {
        var pedido = await _orderRepository.ObterPorIdAsync(pedidoId);
        if (pedido == null)
            throw new InvalidOperationException($"Pedido {pedidoId} não encontrado");

        // Usa o método da entidade que já faz as validações
        pedido.CancelarPedido();

        await _orderRepository.AtualizarAsync(pedido);
        
        await _notificationService.EnviarNotificacao(
            $"Pedido {pedidoId} foi cancelado", 
            "system@ecommerce.com"
        );
    }
}