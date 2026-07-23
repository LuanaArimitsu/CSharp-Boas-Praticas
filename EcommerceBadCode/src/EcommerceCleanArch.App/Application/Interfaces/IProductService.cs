using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Application.Interfaces;

public interface IServicoProduto
{
    Task<Produto?> ObterProdutoPorIdAsync(Guid id);
    Task<IEnumerable<Produto>> ObterTodosProdutosAsync();
    Task<IEnumerable<Produto>> ObterProdutosPorCategoriaAsync(string categoria);
    Task<Produto> CriarProdutoAsync(string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria);
    Task AtualizarProdutoAsync(Guid id, string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria);
    Task AtualizarPrecoProdutoAsync(Guid id, Dinheiro novoPreco);
    Task AtualizarEstoqueProdutoAsync(Guid id, int novoEstoque);
    Task ExcluirProdutoAsync(Guid id);
    Task<bool> ProdutoEstaDisponivelParaVendaAsync(Guid id, int quantidade);
}