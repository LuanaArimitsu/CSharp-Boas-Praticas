using EcommerceCleanArch.Domain.Entities;

namespace EcommerceCleanArch.Domain.Interfaces;

public interface IRepositorioCliente
{
    Task<Cliente?> ObterPorIdAsync(Guid id);
    Task<Cliente?> ObterPorEmailAsync(string email);
    Task<IEnumerable<Cliente>> ObterTodosAsync();
    Task AdicionarAsync(Cliente cliente);
    Task AtualizarAsync(Cliente cliente);
    Task ExcluirAsync(Guid id);
}