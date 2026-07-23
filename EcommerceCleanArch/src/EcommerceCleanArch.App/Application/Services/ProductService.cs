using EcommerceCleanArch.Application.Interfaces;
using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;
using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Application.Services;

public class ServicoProduto(IRepositorioProduto repositorioProduto) : IServicoProduto
{
    private readonly IRepositorioProduto _repositorioProduto = repositorioProduto ?? 
        throw new ArgumentNullException(nameof(repositorioProduto));

    public Task<Produto?> ObterProdutoPorIdAsync(Guid id) => 
        _repositorioProduto.ObterPorIdAsync(id);

    public Task<IEnumerable<Produto>> ObterTodosProdutosAsync() => 
        _repositorioProduto.ObterTodosAsync();

    public Task<IEnumerable<Produto>> ObterProdutosPorCategoriaAsync(string categoria)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(categoria, nameof(categoria));
        return _repositorioProduto.ObterPorCategoriaAsync(categoria);
    }

    public async Task<Produto> CriarProdutoAsync(string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria)
    {
        var produto = new Produto(nome, descricao, preco, quantidadeEstoque, categoria);
        await _repositorioProduto.AdicionarAsync(produto);
        return produto;
    }

    public async Task AtualizarProdutoAsync(Guid id, string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria)
    {
        var produto = await _repositorioProduto.ObterPorIdAsync(id) ?? 
            throw new InvalidOperationException($"Produto com ID {id} não encontrado");

        var produtoAtualizado = new Produto(nome, descricao, preco, quantidadeEstoque, categoria);
        await _repositorioProduto.AtualizarAsync(produtoAtualizado);
    }

    public async Task AtualizarPrecoProdutoAsync(Guid id, Dinheiro novoPreco)
    {
        var produto = await _repositorioProduto.ObterPorIdAsync(id) ?? 
            throw new InvalidOperationException($"Produto com ID {id} não encontrado");

        produto.AtualizarPreco(novoPreco);
        await _repositorioProduto.AtualizarAsync(produto);
    }

    public async Task AtualizarEstoqueProdutoAsync(Guid id, int novoEstoque)
    {
        var produto = await _repositorioProduto.ObterPorIdAsync(id) ?? 
            throw new InvalidOperationException($"Produto com ID {id} não encontrado");

        produto.AtualizarEstoque(novoEstoque);
        await _repositorioProduto.AtualizarAsync(produto);
    }

    public async Task ExcluirProdutoAsync(Guid id)
    {
        var produto = await _repositorioProduto.ObterPorIdAsync(id) ?? 
            throw new InvalidOperationException($"Produto com ID {id} não encontrado");

        produto.Desativar();
        await _repositorioProduto.AtualizarAsync(produto);
    }

    public async Task<bool> ProdutoEstaDisponivelAsync(Guid id, int quantidade)
    {
        var produto = await _repositorioProduto.ObterPorIdAsync(id);
        return produto?.EstaDisponivel(quantidade) ?? false;
    }
}