using EcommerceCleanArch.Domain.Entities;

namespace EcommerceCleanArch.Application.Interfaces;

/// <summary>
/// Interface para operações de pedidos seguindo SOLID
/// Criada para substituir a EcommerceMegaService violadora
/// </summary>
public interface IOrderService
{
    Task<Pedido?> ObterPedidoPorIdAsync(Guid id);
    Task<IEnumerable<Pedido>> ObterPedidosPorClienteAsync(Guid clienteId);
    Task<IEnumerable<Pedido>> ObterTodosPedidosAsync();
    Task<Pedido> CriarPedidoAsync(Guid clienteId);
    Task AdicionarItemAoPedidoAsync(Guid pedidoId, Guid produtoId, int quantidade);
    Task RemoverItemDoPedidoAsync(Guid pedidoId, Guid produtoId);
    Task ConfirmarPedidoAsync(Guid pedidoId);
    Task ConcluirPedidoAsync(Guid pedidoId);
    Task CancelarPedidoAsync(Guid pedidoId);
}