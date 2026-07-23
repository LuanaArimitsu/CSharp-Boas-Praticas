using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.ValueObjects;
using FluentAssertions;

namespace EcommerceCleanArch.Tests.Domain.Entities;

public class PedidoTests
{
    private readonly Guid _clienteIdValido = Guid.NewGuid();

    [Fact]
    public void DeveCriarPedidoComDadosValidos()
    {
        // Act
        var pedido = new Pedido(_clienteIdValido);

        // Assert
        pedido.Id.Should().NotBeEmpty();
        pedido.ClienteId.Should().Be(_clienteIdValido);
        pedido.Itens.Should().BeEmpty();
        pedido.Status.Should().Be(StatusPedido.Pendente);
        pedido.ValorTotal.Quantia.Should().Be(0);
        pedido.CriadoEm.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        pedido.ConcluidoEm.Should().BeNull();
    }

    [Fact]
    public void DeveAdicionarItemAoPedido()
    {
        // Arrange
        var pedido = new Pedido(_clienteIdValido);
        var produto = CriarProdutoValido();

        // Act
        pedido.AdicionarItem(produto, 2);

        // Assert
        pedido.Itens.Should().HaveCount(1);
        pedido.Itens.First().ProdutoId.Should().Be(produto.Id);
        pedido.Itens.First().Quantidade.Should().Be(2);
        pedido.ValorTotal.Quantia.Should().Be(200); // 100 * 2
    }

    [Fact]
    public void DeveAtualizarQuantidadeQuandoAdicionarItemExistente()
    {
        // Arrange
        var pedido = new Pedido(_clienteIdValido);
        var produto = CriarProdutoValido();
        pedido.AdicionarItem(produto, 1);

        // Act
        pedido.AdicionarItem(produto, 2);

        // Assert
        pedido.Itens.Should().HaveCount(1);
        pedido.Itens.First().Quantidade.Should().Be(3); // 1 + 2
        pedido.ValorTotal.Quantia.Should().Be(300); // 100 * 3
    }

    [Fact]
    public void DeveRejeitarAdicaoDeItemComProdutoNulo()
    {
        // Arrange
        var pedido = new Pedido(_clienteIdValido);

        // Act & Assert
        var acao = () => pedido.AdicionarItem(null!, 1);
        acao.Should().Throw<ArgumentNullException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void DeveRejeitarAdicaoDeItemComQuantidadeInvalida(int quantidadeInvalida)
    {
        // Arrange
        var pedido = new Pedido(_clienteIdValido);
        var produto = CriarProdutoValido();

        // Act & Assert
        var acao = () => pedido.AdicionarItem(produto, quantidadeInvalida);
        acao.Should().Throw<ArgumentException>()
            .WithMessage("Quantidade deve ser maior que zero*");
    }

    [Fact]
    public void DeveRejeitarAdicaoDeItemQuandoProdutoNaoEstaDisponivel()
    {
        // Arrange
        var pedido = new Pedido(_clienteIdValido);
        var produto = CriarProdutoValido();
        produto.Desativar(); // Tornar produto indisponível

        // Act & Assert
        var acao = () => pedido.AdicionarItem(produto, 1);
        acao.Should().Throw<InvalidOperationException>()
            .WithMessage("*não está disponível na quantidade solicitada");
    }

    [Fact]
    public void DeveRemoverItemDoPedido()
    {
        // Arrange
        var pedido = new Pedido(_clienteIdValido);
        var produto = CriarProdutoValido();
        pedido.AdicionarItem(produto, 2);

        // Act
        pedido.RemoverItem(produto.Id);

        // Assert
        pedido.Itens.Should().BeEmpty();
        pedido.ValorTotal.Quantia.Should().Be(0);
    }

    [Fact]
    public void DeveIgnorarRemocaoDeItemInexistente()
    {
        // Arrange
        var pedido = new Pedido(_clienteIdValido);
        var produtoId = Guid.NewGuid();

        // Act
        pedido.RemoverItem(produtoId);

        // Assert
        pedido.Itens.Should().BeEmpty();
    }

    [Fact]
    public void DeveConfirmarPedidoComItens()
    {
        // Arrange
        var pedido = new Pedido(_clienteIdValido);
        var produto = CriarProdutoValido();
        pedido.AdicionarItem(produto, 1);

        // Act
        pedido.ConfirmarPedido();

        // Assert
        pedido.Status.Should().Be(StatusPedido.Confirmado);
    }

    [Fact]
    public void DeveRejeitarConfirmacaoDePedidoSemItens()
    {
        // Arrange
        var pedido = new Pedido(_clienteIdValido);

        // Act & Assert
        var acao = () => pedido.ConfirmarPedido();
        acao.Should().Throw<InvalidOperationException>()
            .WithMessage("Não é possível confirmar pedido sem itens");
    }

    [Fact]
    public void DeveConcluirPedidoConfirmado()
    {
        // Arrange
        var pedido = new Pedido(_clienteIdValido);
        var produto = CriarProdutoValido();
        pedido.AdicionarItem(produto, 1);
        pedido.ConfirmarPedido();

        // Act
        pedido.ConcluirPedido();

        // Assert
        pedido.Status.Should().Be(StatusPedido.Concluido);
        pedido.ConcluidoEm.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void DeveRejeitarConclusaoDePedidoNaoConfirmado()
    {
        // Arrange
        var pedido = new Pedido(_clienteIdValido);

        // Act & Assert
        var acao = () => pedido.ConcluirPedido();
        acao.Should().Throw<InvalidOperationException>()
            .WithMessage("Pedido deve estar confirmado antes da conclusão");
    }

    [Fact]
    public void DeveCancelarPedidoPendente()
    {
        // Arrange
        var pedido = new Pedido(_clienteIdValido);

        // Act
        pedido.CancelarPedido();

        // Assert
        pedido.Status.Should().Be(StatusPedido.Cancelado);
    }

    [Fact]
    public void DeveRejeitarCancelamentoDePedidoConcluido()
    {
        // Arrange
        var pedido = new Pedido(_clienteIdValido);
        var produto = CriarProdutoValido();
        pedido.AdicionarItem(produto, 1);
        pedido.ConfirmarPedido();
        pedido.ConcluirPedido();

        // Act & Assert
        var acao = () => pedido.CancelarPedido();
        acao.Should().Throw<InvalidOperationException>()
            .WithMessage("Não é possível cancelar pedido concluído");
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