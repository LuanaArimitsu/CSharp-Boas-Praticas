using EcommerceCleanArch.Domain.ValueObjects;
using FluentAssertions;

namespace EcommerceCleanArch.Tests.Domain.ValueObjects;

public class EmailTests
{
    [Theory]
    [InlineData("usuario@exemplo.com")]
    [InlineData("teste@empresa.com.br")]
    [InlineData("MAIUSCULO@EXEMPLO.COM")]
    public void DeveCriarEmailValido(string emailValido)
    {
        // Act
        var email = new Email(emailValido);

        // Assert
        email.Valor.Should().Be(emailValido.ToLowerInvariant());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void DeveRejeitarEmailNuloOuVazio(string emailInvalido)
    {
        // Act & Assert
        var acao = () => new Email(emailInvalido);
        acao.Should().Throw<ArgumentException>()
            .WithMessage("Email não pode ser nulo ou vazio*");
    }

    [Theory]
    [InlineData("semArroba")]
    [InlineData("sem@ponto")]
    [InlineData("@exemplo.com")]
    [InlineData("usuario@")]
    public void DeveRejeitarEmailComFormatoInvalido(string emailInvalido)
    {
        // Act & Assert
        var acao = () => new Email(emailInvalido);
        acao.Should().Throw<ArgumentException>()
            .WithMessage("Formato de email inválido*");
    }

    [Fact]
    public void DeveConverterImplicitamenteParaString()
    {
        // Arrange
        var email = new Email("teste@exemplo.com");

        // Act
        string emailString = email;

        // Assert
        emailString.Should().Be("teste@exemplo.com");
    }

    [Fact]
    public void DeveConverterImplicitamenteDeString()
    {
        // Arrange
        string emailString = "teste@exemplo.com";

        // Act
        Email email = emailString;

        // Assert
        email.Valor.Should().Be("teste@exemplo.com");
    }

    [Fact]
    public void DeveNormalizarEmailParaMinusculo()
    {
        // Arrange
        var emailMaiusculo = "TESTE@EXEMPLO.COM";

        // Act
        var email = new Email(emailMaiusculo);

        // Assert
        email.Valor.Should().Be("teste@exemplo.com");
    }
}