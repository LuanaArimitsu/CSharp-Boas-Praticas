using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Domain.Entities;

/// <summary>
/// Product entity with clean code practices
/// Demonstrates good domain modeling without complex patterns
/// </summary>
public class Produto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public Dinheiro Preco { get; set; }
    public int QuantidadeEstoque { get; set; }
    public string Categoria { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public bool EstaAtivo { get; set; } = true;

    /// <summary>
    /// Creates a new product with validation
    /// </summary>
    public Produto(string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria)
    {
        ValidateConstructorParameters(nome, descricao, preco, quantidadeEstoque, categoria);
        
        Nome = nome;
        Descricao = descricao;
        Preco = preco;
        QuantidadeEstoque = quantidadeEstoque;
        Categoria = categoria;
    }

    /// <summary>
    /// Updates the product price with validation
    /// </summary>
    public void AtualizarPreco(Dinheiro novoPreco)
    {
        ArgumentNullException.ThrowIfNull(novoPreco, nameof(novoPreco));
        
        if (novoPreco.Quantia <= 0)
            throw new ArgumentException("Price must be greater than zero", nameof(novoPreco));
        
        Preco = novoPreco;
    }

    /// <summary>
    /// Updates the product stock with validation
    /// </summary>
    public void AtualizarEstoque(int novaQuantidade)
    {
        if (novaQuantidade < 0)
            throw new ArgumentException("Stock quantity cannot be negative", nameof(novaQuantidade));
        
        QuantidadeEstoque = novaQuantidade;
    }

    /// <summary>
    /// Deactivates the product (soft delete)
    /// </summary>
    public void Desativar()
    {
        EstaAtivo = false;
    }

    /// <summary>
    /// Activates the product
    /// </summary>
    public void Ativar()
    {
        EstaAtivo = true;
    }

    /// <summary>
    /// Checks if the product is available in the requested quantity
    /// </summary>
    public bool EstaDisponivel(int quantidadeSolicitada)
    {
        if (quantidadeSolicitada <= 0)
            return false;
        
        return EstaAtivo && QuantidadeEstoque >= quantidadeSolicitada;
    }

    /// <summary>
    /// Reduces stock when product is sold
    /// </summary>
    public void ReduzirEstoque(int quantidadeVendida)
    {
        if (quantidadeVendida <= 0)
            throw new ArgumentException("Sold quantity must be positive", nameof(quantidadeVendida));
        
        if (!EstaDisponivel(quantidadeVendida))
            throw new InvalidOperationException("Insufficient stock available");
        
        QuantidadeEstoque -= quantidadeVendida;
    }

    /// <summary>
    /// Gets product display information
    /// </summary>
    public string ObterInformacaoCompleta()
    {
        var status = EstaAtivo ? "Active" : "Inactive";
        return $"{Nome} - {Categoria} - {Preco} - Stock: {QuantidadeEstoque} ({status})";
    }

    private static void ValidateConstructorParameters(string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Product name is required", nameof(nome));
        
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Product description is required", nameof(descricao));
        
        ArgumentNullException.ThrowIfNull(preco, nameof(preco));
        
        if (preco.Quantia <= 0)
            throw new ArgumentException("Price must be greater than zero", nameof(preco));
        
        if (quantidadeEstoque < 0)
            throw new ArgumentException("Stock quantity cannot be negative", nameof(quantidadeEstoque));
        
        if (string.IsNullOrWhiteSpace(categoria))
            throw new ArgumentException("Product category is required", nameof(categoria));
    }
}