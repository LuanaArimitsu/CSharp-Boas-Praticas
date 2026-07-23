using EcommerceCleanArch.Domain.ValueObjects;
using FluentAssertions;

namespace EcommerceCleanArch.Tests.Domain.ValueObjects;

public class DinheiroTests
{
    [Theory]
    [InlineData(100.50)]
    [InlineData(0)]
    [InlineData(999999.99)]
    public void DeveCriarDinheiroComQuantiaValida(decimal quantia)
    {
        // Act
        var dinheiro = new Dinheiro(quantia);

        // Assert
        dinheiro.Quantia.Should().Be(quantia);
        dinheiro.Moeda.Should().Be("BRL");
    }

    [Fact]
    public void DeveCriarDinheiroComMoedaPersonalizada()
    {
        // Arrange
        var quantia = 100.00m;
        var moeda = "USD";

        // Act
        var dinheiro = new Dinheiro(quantia, moeda);

        // Assert
        dinheiro.Quantia.Should().Be(quantia);
        dinheiro.Moeda.Should().Be("USD");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100.50)]
    public void DeveRejeitarQuantiaNegativa(decimal quantiaNegativa)
    {
        // Act & Assert
        var acao = () => new Dinheiro(quantiaNegativa);
        acao.Should().Throw<ArgumentException>()
            .WithMessage("Quantia não pode ser negativa*");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void DeveRejeitarMoedaNulaOuVazia(string moedaInvalida)
    {
        // Act & Assert
        var acao = () => new Dinheiro(100, moedaInvalida);
        acao.Should().Throw<ArgumentException>()
            .WithMessage("Moeda não pode ser nula ou vazia*");
    }

    [Fact]
    public void DeveNormalizarMoedaParaMaiusculo()
    {
        // Arrange
        var moedaMinuscula = "usd";

        // Act
        var dinheiro = new Dinheiro(100, moedaMinuscula);

        // Assert
        dinheiro.Moeda.Should().Be("USD");
    }

    [Fact]
    public void DeveSomarDinheirosComMesmaMoeda()
    {
        // Arrange
        var dinheiro1 = new Dinheiro(100, "BRL");
        var dinheiro2 = new Dinheiro(50, "BRL");

        // Act
        var resultado = dinheiro1 + dinheiro2;

        // Assert
        resultado.Quantia.Should().Be(150);
        resultado.Moeda.Should().Be("BRL");
    }

    [Fact]
    public void DeveRejeitarSomaDeMoedasDiferentes()
    {
        // Arrange
        var dinheiroReal = new Dinheiro(100, "BRL");
        var dinheiroDolar = new Dinheiro(50, "USD");

        // Act & Assert
        var acao = () => dinheiroReal + dinheiroDolar;
        acao.Should().Throw<InvalidOperationException>()
            .WithMessage("Não é possível somar moedas diferentes");
    }

    [Fact]
    public void DeveMultiplicarDinheiroPorQuantidade()
    {
        // Arrange
        var dinheiro = new Dinheiro(25.50m, "BRL");
        var quantidade = 3;

        // Act
        var resultado = dinheiro * quantidade;

        // Assert
        resultado.Quantia.Should().Be(76.50m);
        resultado.Moeda.Should().Be("BRL");
    }

    [Fact]
    public void DeveFormatarToStringCorretamente()
    {
        // Arrange
        var dinheiro = new Dinheiro(123.45m, "USD");

        // Act
        var resultado = dinheiro.ToString();

        // Assert
        // Deve conter o valor numérico (com vírgula ou ponto como separador decimal)
        resultado.Should().Match(r => r.Contains("123.45") || r.Contains("123,45"), 
            "deve conter o valor 123.45 ou 123,45 dependendo da cultura");
        
        // Deve conter a moeda
        resultado.Should().Contain("USD");
        
        // Deve conter os dígitos da quantia
        resultado.Should().Contain("123");
        resultado.Should().Contain("45");
    }

    [Fact]
    public void DeveSerIgualQuandoQuantiaEMoedaSaoIguais()
    {
        // Arrange
        var dinheiro1 = new Dinheiro(100, "BRL");
        var dinheiro2 = new Dinheiro(100, "BRL");

        // Act & Assert
        dinheiro1.Should().Be(dinheiro2);
    }

    [Fact]
    public void DeveSerDiferenteQuandoQuantiaOuMoedaSaoDiferentes()
    {
        // Arrange
        var dinheiro1 = new Dinheiro(100, "BRL");
        var dinheiro2 = new Dinheiro(100, "USD");
        var dinheiro3 = new Dinheiro(200, "BRL");

        // Act & Assert
        dinheiro1.Should().NotBe(dinheiro2);
        dinheiro1.Should().NotBe(dinheiro3);
    }
}