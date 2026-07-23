using EcommerceCleanArch.Application.Services;
using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;
using EcommerceCleanArch.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace EcommerceCleanArch.Tests.Application.Services;

public class ServicoProdutoTests
{
    private readonly Mock<IRepositorioProduto> _repositorioMock;
    private readonly ServicoProduto _servico;

    public ServicoProdutoTests()
    {
        _repositorioMock = new Mock<IRepositorioProduto>();
        _servico = new ServicoProduto(_repositorioMock.Object);
    }

    [Fact]
    public void DeveLancarExcecaoQuandoRepositorioForNulo()
    {
        // Act & Assert
        var acao = () => new ServicoProduto(null!);
        acao.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task DeveObterProdutoPorId()
    {
        // Arrange
        var produtoId = Guid.NewGuid();
        var produto = CriarProdutoValido();
        _repositorioMock.Setup(r => r.ObterPorIdAsync(produtoId))
                       .ReturnsAsync(produto);

        // Act
        var resultado = await _servico.ObterProdutoPorIdAsync(produtoId);

        // Assert
        resultado.Should().Be(produto);
        _repositorioMock.Verify(r => r.ObterPorIdAsync(produtoId), Times.Once);
    }

    [Fact]
    public async Task DeveObterTodosProdutos()
    {
        // Arrange
        var produtos = new[] { CriarProdutoValido(), CriarProdutoValido() };
        _repositorioMock.Setup(r => r.ObterTodosAsync())
                       .ReturnsAsync(produtos);

        // Act
        var resultado = await _servico.ObterTodosProdutosAsync();

        // Assert
        resultado.Should().BeEquivalentTo(produtos);
        _repositorioMock.Verify(r => r.ObterTodosAsync(), Times.Once);
    }

    [Fact]
    public async Task DeveObterProdutosPorCategoria()
    {
        // Arrange
        var categoria = "Eletrônicos";
        var produtos = new[] { CriarProdutoValido() };
        _repositorioMock.Setup(r => r.ObterPorCategoriaAsync(categoria))
                       .ReturnsAsync(produtos);

        // Act
        var resultado = await _servico.ObterProdutosPorCategoriaAsync(categoria);

        // Assert
        resultado.Should().BeEquivalentTo(produtos);
        _repositorioMock.Verify(r => r.ObterPorCategoriaAsync(categoria), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task DeveRejeitarCategoriaInvalida(string categoriaInvalida)
    {
        // Act & Assert
        var acao = async () => await _servico.ObterProdutosPorCategoriaAsync(categoriaInvalida);
        await acao.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task DeveCriarProduto()
    {
        // Arrange
        var nome = "Produto Teste";
        var descricao = "Descrição";
        var preco = new Dinheiro(100.00m);
        var quantidade = 10;
        var categoria = "Eletrônicos";

        // Act
        var resultado = await _servico.CriarProdutoAsync(nome, descricao, preco, quantidade, categoria);

        // Assert
        resultado.Nome.Should().Be(nome);
        resultado.Descricao.Should().Be(descricao);
        resultado.Preco.Should().Be(preco);
        resultado.QuantidadeEstoque.Should().Be(quantidade);
        resultado.Categoria.Should().Be(categoria);
        _repositorioMock.Verify(r => r.AdicionarAsync(It.IsAny<Produto>()), Times.Once);
    }

    [Fact]
    public async Task DeveAtualizarPrecoProduto()
    {
        // Arrange
        var produtoId = Guid.NewGuid();
        var produto = CriarProdutoValido();
        var novoPreco = new Dinheiro(150.00m);
        
        _repositorioMock.Setup(r => r.ObterPorIdAsync(produtoId))
                       .ReturnsAsync(produto);

        // Act
        await _servico.AtualizarPrecoProdutoAsync(produtoId, novoPreco);

        // Assert
        produto.Preco.Should().Be(novoPreco);
        _repositorioMock.Verify(r => r.AtualizarAsync(produto), Times.Once);
    }

    [Fact]
    public async Task DeveRejeitarAtualizacaoDePrecoParaProdutoInexistente()
    {
        // Arrange
        var produtoId = Guid.NewGuid();
        var novoPreco = new Dinheiro(150.00m);
        
        _repositorioMock.Setup(r => r.ObterPorIdAsync(produtoId))
                       .ReturnsAsync((Produto?)null);

        // Act & Assert
        var acao = async () => await _servico.AtualizarPrecoProdutoAsync(produtoId, novoPreco);
        await acao.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage($"Produto com ID {produtoId} não encontrado");
    }

    [Fact]
    public async Task DeveAtualizarEstoqueProduto()
    {
        // Arrange
        var produtoId = Guid.NewGuid();
        var produto = CriarProdutoValido();
        var novoEstoque = 20;
        
        _repositorioMock.Setup(r => r.ObterPorIdAsync(produtoId))
                       .ReturnsAsync(produto);

        // Act
        await _servico.AtualizarEstoqueProdutoAsync(produtoId, novoEstoque);

        // Assert
        produto.QuantidadeEstoque.Should().Be(novoEstoque);
        _repositorioMock.Verify(r => r.AtualizarAsync(produto), Times.Once);
    }

    [Fact]
    public async Task DeveExcluirProduto()
    {
        // Arrange
        var produtoId = Guid.NewGuid();
        var produto = CriarProdutoValido();
        
        _repositorioMock.Setup(r => r.ObterPorIdAsync(produtoId))
                       .ReturnsAsync(produto);

        // Act
        await _servico.ExcluirProdutoAsync(produtoId);

        // Assert
        produto.EstaAtivo.Should().BeFalse();
        _repositorioMock.Verify(r => r.AtualizarAsync(produto), Times.Once);
    }

    [Theory]
    [InlineData(10, 5, true)]
    [InlineData(10, 10, true)]
    [InlineData(10, 15, false)]
    public async Task DeveVerificarDisponibilidadeDoProduto(int estoque, int quantidade, bool deveEstarDisponivel)
    {
        // Arrange
        var produtoId = Guid.NewGuid();
        var produto = new Produto("Teste", "Desc", new Dinheiro(100), estoque, "Cat");
        
        _repositorioMock.Setup(r => r.ObterPorIdAsync(produtoId))
                       .ReturnsAsync(produto);

        // Act
        var resultado = await _servico.ProdutoEstaDisponivelParaVendaAsync(produtoId, quantidade);

        // Assert
        resultado.Should().Be(deveEstarDisponivel);
    }

    [Fact]
    public async Task DeveRetornarFalseParaProdutoInexistente()
    {
        // Arrange
        var produtoId = Guid.NewGuid();
        _repositorioMock.Setup(r => r.ObterPorIdAsync(produtoId))
                       .ReturnsAsync((Produto?)null);

        // Act
        var resultado = await _servico.ProdutoEstaDisponivelParaVendaAsync(produtoId, 1);

        // Assert
        resultado.Should().BeFalse();
    }

    private static Produto CriarProdutoValido()
    {
        return new Produto(
            "Produto Teste",
            "Descrição do produto",
            new Dinheiro(100.00m),
            10,
            "Eletrônicos"
        );
    }
}