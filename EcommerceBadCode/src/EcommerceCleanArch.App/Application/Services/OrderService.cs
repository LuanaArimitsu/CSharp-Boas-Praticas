using EcommerceCleanArch.Application.Interfaces;
using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Application.Services;

public class ServicoPedido(IRepositorioPedido repositorioPedido, IRepositorioProduto repositorioProduto) : IServicoPedido
{
    private readonly IRepositorioPedido _repositorioPedido = repositorioPedido ?? 
        throw new ArgumentNullException(nameof(repositorioPedido));
    private readonly IRepositorioProduto _repositorioProduto = repositorioProduto ?? 
        throw new ArgumentNullException(nameof(repositorioProduto));

    public Task<Pedido?> ObterPedidoPorIdAsync(Guid id) => 
        _repositorioPedido.ObterPorIdAsync(id);

    public Task<IEnumerable<Pedido>> ObterPedidosPorClienteAsync(Guid clienteId) => 
        _repositorioPedido.ObterPorClienteIdAsync(clienteId);

    public Task<IEnumerable<Pedido>> ObterTodosPedidosAsync() => 
        _repositorioPedido.ObterTodosAsync();

    public async Task<Pedido> CriarPedidoAsync(Guid clienteId)
    {
        var pedido = new Pedido(clienteId);
        await _repositorioPedido.AdicionarAsync(pedido);
        return pedido;
    }

    public async Task AdicionarItemAoPedidoAsync(Guid pedidoId, Guid produtoId, int quantidade)
    {
        var pedido = await _repositorioPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Pedido com ID {pedidoId} não encontrado");

        var produto = await _repositorioProduto.ObterPorIdAsync(produtoId) ?? 
            throw new InvalidOperationException($"Produto com ID {produtoId} não encontrado");

        pedido.AdicionarItem(produto, quantidade);
        await _repositorioPedido.AtualizarAsync(pedido);
    }

    public async Task RemoverItemDoPedidoAsync(Guid pedidoId, Guid produtoId)
    {
        var pedido = await _repositorioPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Pedido com ID {pedidoId} não encontrado");

        pedido.RemoverItem(produtoId);
        await _repositorioPedido.AtualizarAsync(pedido);
    }

    public async Task ConfirmarPedidoAsync(Guid pedidoId)
    {
        var pedido = await _repositorioPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Pedido com ID {pedidoId} não encontrado");

        pedido.ConfirmarPedido();
        await _repositorioPedido.AtualizarAsync(pedido);
    }

    public async Task ConcluirPedidoAsync(Guid pedidoId)
    {
        var pedido = await _repositorioPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Pedido com ID {pedidoId} não encontrado");

        pedido.ConcluirPedido();
        await _repositorioPedido.AtualizarAsync(pedido);
    }

    public async Task CancelarPedidoAsync(Guid pedidoId)
    {
        var pedido = await _repositorioPedido.ObterPorIdAsync(pedidoId) ?? 
            throw new InvalidOperationException($"Pedido com ID {pedidoId} não encontrado");

        pedido.CancelarPedido();
        await _repositorioPedido.AtualizarAsync(pedido);
    }
}