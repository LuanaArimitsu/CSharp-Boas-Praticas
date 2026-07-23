using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Infrastructure.Repositories;

public class RepositorioProduto : IRepositorioProduto
{
    private readonly List<Produto> _produtos = [];

    public Task<Produto?> ObterPorIdAsync(Guid id) => 
        Task.FromResult(_produtos.FirstOrDefault(p => p.Id == id));

    public Task<IEnumerable<Produto>> ObterTodosAsync() => 
        Task.FromResult(_produtos.Where(p => p.EstaAtivo).AsEnumerable());

    public Task<IEnumerable<Produto>> ObterPorCategoriaAsync(string categoria) => 
        Task.FromResult(_produtos.Where(p => p.EstaAtivo && 
            p.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase)));

    public Task AdicionarAsync(Produto produto)
    {
        ArgumentNullException.ThrowIfNull(produto, nameof(produto));
        _produtos.Add(produto);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(Produto produto)
    {
        ArgumentNullException.ThrowIfNull(produto, nameof(produto));

        var produtoExistente = _produtos.FirstOrDefault(p => p.Id == produto.Id);
        if (produtoExistente is not null)
        {
            var indice = _produtos.IndexOf(produtoExistente);
            _produtos[indice] = produto;
        }

        return Task.CompletedTask;
    }

    public Task ExcluirAsync(Guid id)
    {
        var produto = _produtos.FirstOrDefault(p => p.Id == id);
        if (produto is not null)
            _produtos.Remove(produto);

        return Task.CompletedTask;
    }
}