using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Application.Interfaces;

/// <summary>
/// Interface para operações de produtos seguindo SOLID
/// Criada para substituir a EcommerceMegaService violadora
/// </summary>
public interface IProductService
{
    Task<Produto?> ObterProdutoPorIdAsync(Guid id);
    Task<IEnumerable<Produto>> ObterTodosProdutosAsync();
    Task<IEnumerable<Produto>> ObterProdutosPorCategoriaAsync(string categoria);
    Task<Produto> CriarProdutoAsync(string nome, string descricao, Dinheiro preco, int quantidade, string categoria);
    Task AtualizarProdutoAsync(Guid id, string nome, string descricao, Dinheiro preco, int quantidade, string categoria);
    Task AtualizarPrecoProdutoAsync(Guid id, Dinheiro novoPreco);
    Task AtualizarEstoqueProdutoAsync(Guid id, int novoEstoque);
    Task ExcluirProdutoAsync(Guid id);
    Task<bool> ProdutoEstaDisponivelAsync(Guid id, int quantidade);
}