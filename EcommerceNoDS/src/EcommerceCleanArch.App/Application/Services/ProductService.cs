using EcommerceCleanArch.Application.Interfaces;
using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;
using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Application.Services;

/// <summary>
/// Serviço de produtos seguindo SRP - apenas responsabilidade de produtos
/// Implementação limpa para substituir EcommerceMegaService
/// </summary>
public class ProductService : IProductService
{
    private readonly IRepositorioProduto _productRepository;
    private readonly IServicoNotificacao _notificationService;

    public ProductService(
        IRepositorioProduto productRepository,
        IServicoNotificacao notificationService)
    {
        _productRepository = productRepository;
        _notificationService = notificationService;
    }

    public async Task<Produto?> ObterProdutoPorIdAsync(Guid id)
    {
        var produto = await _productRepository.ObterPorIdAsync(id);
        
        if (produto != null)
        {
            await _notificationService.EnviarNotificacao(
                $"Produto {produto.Nome} foi consultado", 
                "system@ecommerce.com"
            );
        }

        return produto;
    }

    public async Task<IEnumerable<Produto>> ObterTodosProdutosAsync()
    {
        var produtos = await _productRepository.ObterTodosAsync();
        
        await _notificationService.EnviarNotificacao(
            $"Consulta realizada: {produtos.Count()} produtos encontrados", 
            "system@ecommerce.com"
        );

        return produtos;
    }

    public async Task<IEnumerable<Produto>> ObterProdutosPorCategoriaAsync(string categoria)
    {
        var produtos = await _productRepository.ObterPorCategoriaAsync(categoria);
        
        await _notificationService.EnviarNotificacao(
            $"Consulta por categoria '{categoria}': {produtos.Count()} produtos encontrados", 
            "system@ecommerce.com"
        );

        return produtos;
    }

    public async Task<Produto> CriarProdutoAsync(string nome, string descricao, Dinheiro preco, int quantidade, string categoria)
    {
        var produto = new Produto(nome, descricao, preco, quantidade, categoria);

        await _productRepository.AdicionarAsync(produto);
        
        await _notificationService.EnviarNotificacao(
            $"Novo produto criado: {nome} na categoria {categoria}", 
            "system@ecommerce.com"
        );

        return produto;
    }

    public async Task AtualizarProdutoAsync(Guid id, string nome, string descricao, Dinheiro preco, int quantidade, string categoria)
    {
        var produto = await _productRepository.ObterPorIdAsync(id);
        if (produto == null)
            throw new InvalidOperationException($"Produto {id} não encontrado");

        produto.Nome = nome;
        produto.Descricao = descricao;
        produto.Preco = preco;
        produto.QuantidadeEstoque = quantidade;
        produto.Categoria = categoria;

        await _productRepository.AtualizarAsync(produto);
        
        await _notificationService.EnviarNotificacao(
            $"Produto {nome} foi atualizado", 
            "system@ecommerce.com"
        );
    }

    public async Task AtualizarPrecoProdutoAsync(Guid id, Dinheiro novoPreco)
    {
        var produto = await _productRepository.ObterPorIdAsync(id);
        if (produto == null)
            throw new InvalidOperationException($"Produto {id} não encontrado");

        var precoAntigo = produto.Preco;
        produto.Preco = novoPreco;

        await _productRepository.AtualizarAsync(produto);
        
        await _notificationService.EnviarNotificacao(
            $"Preço do produto {produto.Nome} alterado de {precoAntigo} para {novoPreco}", 
            "system@ecommerce.com"
        );
    }

    public async Task AtualizarEstoqueProdutoAsync(Guid id, int novoEstoque)
    {
        var produto = await _productRepository.ObterPorIdAsync(id);
        if (produto == null)
            throw new InvalidOperationException($"Produto {id} não encontrado");

        var estoqueAntigo = produto.QuantidadeEstoque;
        produto.QuantidadeEstoque = novoEstoque;

        await _productRepository.AtualizarAsync(produto);
        
        await _notificationService.EnviarNotificacao(
            $"Estoque do produto {produto.Nome} alterado de {estoqueAntigo} para {novoEstoque}", 
            "system@ecommerce.com"
        );
    }

    public async Task ExcluirProdutoAsync(Guid id)
    {
        var produto = await _productRepository.ObterPorIdAsync(id);
        if (produto == null)
            throw new InvalidOperationException($"Produto {id} não encontrado");

        produto.EstaAtivo = false;
        await _productRepository.AtualizarAsync(produto);
        
        await _notificationService.EnviarNotificacao(
            $"Produto {produto.Nome} foi desativado", 
            "system@ecommerce.com"
        );
    }

    public async Task<bool> ProdutoEstaDisponivelAsync(Guid id, int quantidade)
    {
        var produto = await _productRepository.ObterPorIdAsync(id);
        return produto?.EstaAtivo == true && produto.QuantidadeEstoque >= quantidade;
    }
}