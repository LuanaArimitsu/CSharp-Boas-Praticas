using EcommerceCleanArch.Domain.Entities;

namespace EcommerceCleanArch.Domain.Interfaces;

public interface IRepositorioProduto
{
    Task<Produto?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<Produto>> ObterTodosAsync();
    Task<IEnumerable<Produto>> ObterPorCategoriaAsync(string categoria);
    Task AdicionarAsync(Produto produto);
    Task AtualizarAsync(Produto produto);
    Task ExcluirAsync(Guid id);
}