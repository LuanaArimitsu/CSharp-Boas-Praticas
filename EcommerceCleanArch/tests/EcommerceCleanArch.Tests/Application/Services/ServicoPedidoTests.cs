using EcommerceCleanArch.Application.Services;
using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.Interfaces;
using EcommerceCleanArch.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace EcommerceCleanArch.Tests.Application.Services;

public class ServicoPedidoTests
{
    private readonly Mock<IRepositorioPedido> _repositorioPedidoMock;
    private readonly Mock<IRepositorioProduto> _repositorioProdutoMock;
    private readonly ServicoPedido _servico;

    public ServicoPedidoTests()
    {
        _repositorioPedidoMock = new Mock<IRepositorioPedido>();
        _repositorioProdutoMock = new Mock<IRepositorioProduto>();
        _servico = new ServicoPedido(_repositorioPedidoMock.Object, _repositorioProdutoMock.Object);
    }

    [Fact]
    public void DeveLancarExcecaoQuandoRepositorioPedidoForNulo()
    {
        // Act & Assert
        var acao = () => new ServicoPedido(null!, _repositorioProdutoMock.Object);
        acao.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void DeveLancarExcecaoQuandoRepositorioProdutoForNulo()
    {
        // Act & Assert
        var acao = () => new ServicoPedido(_repositorioPedidoMock.Object, null!);
        acao.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task DeveObterPedidoPorId()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var pedido = CriarPedidoValido();
        _repositorioPedidoMock.Setup(r => r.ObterPorIdAsync(pedidoId))
                             .ReturnsAsync(pedido);

        // Act
        var resultado = await _servico.ObterPedidoPorIdAsync(pedidoId);

        // Assert
        resultado.Should().Be(pedido);
        _repositorioPedidoMock.Verify(r => r.ObterPorIdAsync(pedidoId), Times.Once);
    }

    [Fact]
    public async Task DeveObterPedidosPorCliente()
    {
        // Arrange
        var clienteId = Guid.NewGuid();
        var pedidos = new[] { CriarPedidoValido(), CriarPedidoValido() };
        _repositorioPedidoMock.Setup(r => r.ObterPorClienteIdAsync(clienteId))
                             .ReturnsAsync(pedidos);

        // Act
        var resultado = await _servico.ObterPedidosPorClienteAsync(clienteId);

        // Assert
        resultado.Should().BeEquivalentTo(pedidos);
        _repositorioPedidoMock.Verify(r => r.ObterPorClienteIdAsync(clienteId), Times.Once);
    }

    [Fact]
    public async Task DeveCriarPedido()
    {
        // Arrange
        var clienteId = Guid.NewGuid();

        // Act
        var resultado = await _servico.CriarPedidoAsync(clienteId);

        // Assert
        resultado.ClienteId.Should().Be(clienteId);
        resultado.Status.Should().Be(StatusPedido.Pendente);
        _repositorioPedidoMock.Verify(r => r.AdicionarAsync(It.IsAny<Pedido>()), Times.Once);
    }

    [Fact]
    public async Task DeveAdicionarItemAoPedido()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var quantidade = 2;
        var pedido = CriarPedidoValido();
        var produto = CriarProdutoValido();
        var produtoId = produto.Id; // Use the actual product ID

        _repositorioPedidoMock.Setup(r => r.ObterPorIdAsync(pedidoId))
                             .ReturnsAsync(pedido);
        _repositorioProdutoMock.Setup(r => r.ObterPorIdAsync(produtoId))
                              .ReturnsAsync(produto);

        // Act
        await _servico.AdicionarItemAoPedidoAsync(pedidoId, produtoId, quantidade);

        // Assert
        pedido.Itens.Should().HaveCount(1);
        pedido.Itens.First().ProdutoId.Should().Be(produtoId);
        pedido.Itens.First().Quantidade.Should().Be(quantidade);
        _repositorioPedidoMock.Verify(r => r.AtualizarAsync(pedido), Times.Once);
    }

    [Fact]
    public async Task DeveRejeitarAdicaoDeItemQuandoPedidoNaoExiste()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var produtoId = Guid.NewGuid();
        
        _repositorioPedidoMock.Setup(r => r.ObterPorIdAsync(pedidoId))
                             .ReturnsAsync((Pedido?)null);

        // Act & Assert
        var acao = async () => await _servico.AdicionarItemAoPedidoAsync(pedidoId, produtoId, 1);
        await acao.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage($"Pedido com ID {pedidoId} não encontrado");
    }

    [Fact]
    public async Task DeveRejeitarAdicaoDeItemQuandoProdutoNaoExiste()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var produtoId = Guid.NewGuid();
        var pedido = CriarPedidoValido();
        
        _repositorioPedidoMock.Setup(r => r.ObterPorIdAsync(pedidoId))
                             .ReturnsAsync(pedido);
        _repositorioProdutoMock.Setup(r => r.ObterPorIdAsync(produtoId))
                              .ReturnsAsync((Produto?)null);

        // Act & Assert
        var acao = async () => await _servico.AdicionarItemAoPedidoAsync(pedidoId, produtoId, 1);
        await acao.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage($"Produto com ID {produtoId} não encontrado");
    }

    [Fact]
    public async Task DeveRemoverItemDoPedido()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var produtoId = Guid.NewGuid();
        var pedido = CriarPedidoValido();
        var produto = CriarProdutoValido();
        
        pedido.AdicionarItem(produto, 1);
        
        _repositorioPedidoMock.Setup(r => r.ObterPorIdAsync(pedidoId))
                             .ReturnsAsync(pedido);

        // Act
        await _servico.RemoverItemDoPedidoAsync(pedidoId, produto.Id);

        // Assert
        pedido.Itens.Should().BeEmpty();
        _repositorioPedidoMock.Verify(r => r.AtualizarAsync(pedido), Times.Once);
    }

    [Fact]
    public async Task DeveConfirmarPedido()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var pedido = CriarPedidoValido();
        var produto = CriarProdutoValido();
        pedido.AdicionarItem(produto, 1);
        
        _repositorioPedidoMock.Setup(r => r.ObterPorIdAsync(pedidoId))
                             .ReturnsAsync(pedido);

        // Act
        await _servico.ConfirmarPedidoAsync(pedidoId);

        // Assert
        pedido.Status.Should().Be(StatusPedido.Confirmado);
        _repositorioPedidoMock.Verify(r => r.AtualizarAsync(pedido), Times.Once);
    }

    [Fact]
    public async Task DeveConcluirPedido()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var pedido = CriarPedidoValido();
        var produto = CriarProdutoValido();
        pedido.AdicionarItem(produto, 1);
        pedido.ConfirmarPedido();
        
        _repositorioPedidoMock.Setup(r => r.ObterPorIdAsync(pedidoId))
                             .ReturnsAsync(pedido);

        // Act
        await _servico.ConcluirPedidoAsync(pedidoId);

        // Assert
        pedido.Status.Should().Be(StatusPedido.Concluido);
        _repositorioPedidoMock.Verify(r => r.AtualizarAsync(pedido), Times.Once);
    }

    [Fact]
    public async Task DeveCancelarPedido()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var pedido = CriarPedidoValido();
        
        _repositorioPedidoMock.Setup(r => r.ObterPorIdAsync(pedidoId))
                             .ReturnsAsync(pedido);

        // Act
        await _servico.CancelarPedidoAsync(pedidoId);

        // Assert
        pedido.Status.Should().Be(StatusPedido.Cancelado);
        _repositorioPedidoMock.Verify(r => r.AtualizarAsync(pedido), Times.Once);
    }

    private static Pedido CriarPedidoValido()
    {
        return new Pedido(Guid.NewGuid());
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