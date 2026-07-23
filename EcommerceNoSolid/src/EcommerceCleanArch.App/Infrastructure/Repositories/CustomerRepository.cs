using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Infrastructure.Repositories;

public class RepositorioCliente : IRepositorioCliente
{
    private readonly List<Cliente> _clientes = [];

    public Task<Cliente?> ObterPorIdAsync(Guid id) => 
        Task.FromResult(_clientes.FirstOrDefault(c => c.Id == id));

    public Task<Cliente?> ObterPorEmailAsync(string email) => 
        Task.FromResult(_clientes.FirstOrDefault(c => 
            c.Email.Valor.Equals(email, StringComparison.OrdinalIgnoreCase)));

    public Task<IEnumerable<Cliente>> ObterTodosAsync() => 
        Task.FromResult(_clientes.Where(c => c.EstaAtivo).AsEnumerable());

    public Task AdicionarAsync(Cliente cliente)
    {
        ArgumentNullException.ThrowIfNull(cliente, nameof(cliente));
        _clientes.Add(cliente);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(Cliente cliente)
    {
        ArgumentNullException.ThrowIfNull(cliente, nameof(cliente));

        var clienteExistente = _clientes.FirstOrDefault(c => c.Id == cliente.Id);
        if (clienteExistente is not null)
        {
            var indice = _clientes.IndexOf(clienteExistente);
            _clientes[indice] = cliente;
        }

        return Task.CompletedTask;
    }

    public Task ExcluirAsync(Guid id)
    {
        var cliente = _clientes.FirstOrDefault(c => c.Id == id);
        if (cliente is not null)
            _clientes.Remove(cliente);

        return Task.CompletedTask;
    }
}