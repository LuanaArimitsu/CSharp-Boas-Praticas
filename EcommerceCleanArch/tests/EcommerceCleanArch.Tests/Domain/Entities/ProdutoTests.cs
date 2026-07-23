using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.ValueObjects;
using FluentAssertions;

namespace EcommerceCleanArch.Tests.Domain.Entities;

public class ProdutoTests
{
    private readonly Dinheiro _precoValido = new(100.00m);
    private const string NomeValido = "Produto Teste";
    private const string DescricaoValida = "Descrição do produto teste";
    private const string CategoriaValida = "Eletrônicos";
    private const int EstoqueValido = 10;

    [Fact]
    public void DeveCriarProdutoComDadosValidos()
    {
        // Act
        var produto = new Produto(NomeValido, DescricaoValida, _precoValido, EstoqueValido, CategoriaValida);

        // Assert
        produto.Id.Should().NotBeEmpty();
        produto.Nome.Should().Be(NomeValido);
        produto.Descricao.Should().Be(DescricaoValida);
        produto.Preco.Should().Be(_precoValido);
        produto.QuantidadeEstoque.Should().Be(EstoqueValido);
        produto.Categoria.Should().Be(CategoriaValida);
        produto.CriadoEm.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        produto.EstaAtivo.Should().BeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void DeveRejeitarNomeInvalido(string nomeInvalido)
    {
        // Act & Assert
        var acao = () => new Produto(nomeInvalido, DescricaoValida, _precoValido, EstoqueValido, CategoriaValida);
        acao.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void DeveRejeitarDescricaoInvalida(string descricaoInvalida)
    {
        // Act & Assert
        var acao = () => new Produto(NomeValido, descricaoInvalida, _precoValido, EstoqueValido, CategoriaValida);
        acao.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void DeveRejeitarPrecoNulo()
    {
        // Act & Assert
        var acao = () => new Produto(NomeValido, DescricaoValida, null!, EstoqueValido, CategoriaValida);
        acao.Should().Throw<ArgumentNullException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void DeveRejeitarCategoriaInvalida(string categoriaInvalida)
    {
        // Act & Assert
        var acao = () => new Produto(NomeValido, DescricaoValida, _precoValido, EstoqueValido, categoriaInvalida);
        acao.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void DeveAtualizarPreco()
    {
        // Arrange
        var produto = new Produto(NomeValido, DescricaoValida, _precoValido, EstoqueValido, CategoriaValida);
        var novoPreco = new Dinheiro(150.00m);

        // Act
        produto.AtualizarPreco(novoPreco);

        // Assert
        produto.Preco.Should().Be(novoPreco);
    }

    [Fact]
    public void DeveRejeitarAtualizacaoDePrecoNulo()
    {
        // Arrange
        var produto = new Produto(NomeValido, DescricaoValida, _precoValido, EstoqueValido, CategoriaValida);

        // Act & Assert
        var acao = () => produto.AtualizarPreco(null!);
        acao.Should().Throw<ArgumentNullException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    [InlineData(100)]
    public void DeveAtualizarEstoque(int novoEstoque)
    {
        // Arrange
        var produto = new Produto(NomeValido, DescricaoValida, _precoValido, EstoqueValido, CategoriaValida);

        // Act
        produto.AtualizarEstoque(novoEstoque);

        // Assert
        produto.QuantidadeEstoque.Should().Be(novoEstoque);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-10)]
    public void DeveRejeitarEstoqueNegativo(int estoqueNegativo)
    {
        // Arrange
        var produto = new Produto(NomeValido, DescricaoValida, _precoValido, EstoqueValido, CategoriaValida);

        // Act & Assert
        var acao = () => produto.AtualizarEstoque(estoqueNegativo);
        acao.Should().Throw<ArgumentException>()
            .WithMessage("Quantidade do estoque não pode ser negativa*");
    }

    [Fact]
    public void DeveDesativarProduto()
    {
        // Arrange
        var produto = new Produto(NomeValido, DescricaoValida, _precoValido, EstoqueValido, CategoriaValida);

        // Act
        produto.Desativar();

        // Assert
        produto.EstaAtivo.Should().BeFalse();
    }

    [Fact]
    public void DeveAtivarProduto()
    {
        // Arrange
        var produto = new Produto(NomeValido, DescricaoValida, _precoValido, EstoqueValido, CategoriaValida);
        produto.Desativar();

        // Act
        produto.Ativar();

        // Assert
        produto.EstaAtivo.Should().BeTrue();
    }

    [Theory]
    [InlineData(10, 5, true)]
    [InlineData(10, 10, true)]
    [InlineData(10, 15, false)]
    [InlineData(0, 1, false)]
    public void DeveVerificarDisponibilidadeCorretamente(int estoque, int quantidadeSolicitada, bool deveEstarDisponivel)
    {
        // Arrange
        var produto = new Produto(NomeValido, DescricaoValida, _precoValido, estoque, CategoriaValida);

        // Act
        var disponivel = produto.EstaDisponivel(quantidadeSolicitada);

        // Assert
        disponivel.Should().Be(deveEstarDisponivel);
    }

    [Fact]
    public void ProdutoDesativadoNaoDeveEstarDisponivel()
    {
        // Arrange
        var produto = new Produto(NomeValido, DescricaoValida, _precoValido, EstoqueValido, CategoriaValida);
        produto.Desativar();

        // Act
        var disponivel = produto.EstaDisponivel(5);

        // Assert
        disponivel.Should().BeFalse();
    }
}