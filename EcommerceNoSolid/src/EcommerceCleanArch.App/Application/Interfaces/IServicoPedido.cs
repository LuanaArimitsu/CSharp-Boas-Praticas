using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Application.Interfaces;

// ✅ Interface para serviço de pedidos com padrão Observer
public interface IServicoPedido
{
    Task<Pedido> CriarPedidoAsync(Guid clienteId);
    Task ConfirmarPedidoAsync(Guid pedidoId);
    Task ConcluirPedidoAsync(Guid pedidoId);
    Task CancelarPedidoAsync(Guid pedidoId);
    
    // Métodos para gerenciar observers
    void AdicionarObservador(IObservadorPedido observador);
    void RemoverObservador(IObservadorPedido observador);
}