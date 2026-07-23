using EcommerceCleanArch.Domain.Entities;

namespace EcommerceCleanArch.Domain.Interfaces;

public interface IRepositorioPedido
{
    Task<Pedido?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<Pedido>> ObterPorClienteIdAsync(Guid clienteId);
    Task<IEnumerable<Pedido>> ObterTodosAsync();
    Task AdicionarAsync(Pedido pedido);
    Task AtualizarAsync(Pedido pedido);
    Task ExcluirAsync(Guid id);
}