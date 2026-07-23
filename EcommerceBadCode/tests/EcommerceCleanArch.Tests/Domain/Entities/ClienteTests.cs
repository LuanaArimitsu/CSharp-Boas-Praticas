using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.ValueObjects;
using FluentAssertions;

namespace EcommerceCleanArch.Tests.Domain.Entities;

public class ClienteTests
{
    private readonly Email _emailValido = new("teste@exemplo.com");
    private const string NomeValido = "João Silva";
    private const string TelefoneValido = "(11) 99999-9999";
    private const string EnderecoValido = "Rua das Flores, 123";

    [Fact]
    public void DeveCriarClienteComDadosValidos()
    {
        // Act
        var cliente = new Cliente(NomeValido, _emailValido, TelefoneValido, EnderecoValido);

        // Assert
        cliente.Id.Should().NotBeEmpty();
        cliente.Nome.Should().Be(NomeValido);
        cliente.Email.Should().Be(_emailValido);
        cliente.Telefone.Should().Be(TelefoneValido);
        cliente.Endereco.Should().Be(EnderecoValido);
        cliente.CriadoEm.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        cliente.EstaAtivo.Should().BeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void DeveRejeitarNomeInvalido(string nomeInvalido)
    {
        // Act & Assert
        var acao = () => new Cliente(nomeInvalido, _emailValido, TelefoneValido, EnderecoValido);
        acao.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void DeveRejeitarEmailNulo()
    {
        // Act & Assert
        var acao = () => new Cliente(NomeValido, null!, TelefoneValido, EnderecoValido);
        acao.Should().Throw<ArgumentNullException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void DeveRejeitarTelefoneInvalido(string telefoneInvalido)
    {
        // Act & Assert
        var acao = () => new Cliente(NomeValido, _emailValido, telefoneInvalido, EnderecoValido);
        acao.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void DeveRejeitarEnderecoInvalido(string enderecoInvalido)
    {
        // Act & Assert
        var acao = () => new Cliente(NomeValido, _emailValido, TelefoneValido, enderecoInvalido);
        acao.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void DeveAtualizarEmail()
    {
        // Arrange
        var cliente = new Cliente(NomeValido, _emailValido, TelefoneValido, EnderecoValido);
        var novoEmail = new Email("novo@exemplo.com");

        // Act
        cliente.AtualizarEmail(novoEmail);

        // Assert
        cliente.Email.Should().Be(novoEmail);
    }

    [Fact]
    public void DeveRejeitarAtualizacaoDeEmailNulo()
    {
        // Arrange
        var cliente = new Cliente(NomeValido, _emailValido, TelefoneValido, EnderecoValido);

        // Act & Assert
        var acao = () => cliente.AtualizarEmail(null!);
        acao.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void DeveAtualizarEndereco()
    {
        // Arrange
        var cliente = new Cliente(NomeValido, _emailValido, TelefoneValido, EnderecoValido);
        var novoEndereco = "Avenida Paulista, 1000";

        // Act
        cliente.AtualizarEndereco(novoEndereco);

        // Assert
        cliente.Endereco.Should().Be(novoEndereco);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void DeveRejeitarAtualizacaoDeEnderecoInvalido(string enderecoInvalido)
    {
        // Arrange
        var cliente = new Cliente(NomeValido, _emailValido, TelefoneValido, EnderecoValido);

        // Act & Assert
        var acao = () => cliente.AtualizarEndereco(enderecoInvalido);
        acao.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void DeveDesativarCliente()
    {
        // Arrange
        var cliente = new Cliente(NomeValido, _emailValido, TelefoneValido, EnderecoValido);

        // Act
        cliente.Desativar();

        // Assert
        cliente.EstaAtivo.Should().BeFalse();
    }

    [Fact]
    public void DeveAtivarCliente()
    {
        // Arrange
        var cliente = new Cliente(NomeValido, _emailValido, TelefoneValido, EnderecoValido);
        cliente.Desativar();

        // Act
        cliente.Ativar();

        // Assert
        cliente.EstaAtivo.Should().BeTrue();
    }
}