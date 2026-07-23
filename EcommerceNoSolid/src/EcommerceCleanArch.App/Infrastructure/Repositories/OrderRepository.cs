using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Infrastructure.Repositories;

public class RepositorioPedido : IRepositorioPedido
{
    private readonly List<Pedido> _pedidos = [];

    public Task<Pedido?> ObterPorIdAsync(Guid id) => 
        Task.FromResult(_pedidos.FirstOrDefault(o => o.Id == id));

    public Task<IEnumerable<Pedido>> ObterPorClienteIdAsync(Guid clienteId) => 
        Task.FromResult(_pedidos.Where(o => o.ClienteId == clienteId));

    public Task<IEnumerable<Pedido>> ObterTodosAsync() => 
        Task.FromResult(_pedidos.AsEnumerable());

    public Task AdicionarAsync(Pedido pedido)
    {
        ArgumentNullException.ThrowIfNull(pedido, nameof(pedido));
        _pedidos.Add(pedido);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(Pedido pedido)
    {
        ArgumentNullException.ThrowIfNull(pedido, nameof(pedido));

        var pedidoExistente = _pedidos.FirstOrDefault(o => o.Id == pedido.Id);
        if (pedidoExistente is not null)
        {
            var indice = _pedidos.IndexOf(pedidoExistente);
            _pedidos[indice] = pedido;
        }

        return Task.CompletedTask;
    }

    public Task ExcluirAsync(Guid id)
    {
        var pedido = _pedidos.FirstOrDefault(o => o.Id == id);
        if (pedido is not null)
            _pedidos.Remove(pedido);

        return Task.CompletedTask;
    }
}