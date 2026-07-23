using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Domain.Entities;

public class Produto
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Nome { get; private set; }
    public string Descricao { get; private set; }
    public Dinheiro Preco { get; private set; }
    public int QuantidadeEstoque { get; private set; }
    public string Categoria { get; private set; }
    public DateTime CriadoEm { get; private set; } = DateTime.UtcNow;
    public bool EstaAtivo { get; private set; } = true;

    public Produto(string nome, string descricao, Dinheiro preco, int quantidadeEstoque, string categoria)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome não pode ser nulo ou vazio", nameof(nome));
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Descrição não pode ser nula ou vazia", nameof(descricao));
        ArgumentNullException.ThrowIfNull(preco, nameof(preco));
        if (string.IsNullOrWhiteSpace(categoria))
            throw new ArgumentException("Categoria não pode ser nula ou vazia", nameof(categoria));

        Nome = nome;
        Descricao = descricao;
        Preco = preco;
        QuantidadeEstoque = quantidadeEstoque;
        Categoria = categoria;
    }

    public void AtualizarPreco(Dinheiro novoPreco) => 
        Preco = novoPreco ?? throw new ArgumentNullException(nameof(novoPreco));

    public void AtualizarEstoque(int quantidade) => 
        QuantidadeEstoque = quantidade >= 0 ? quantidade : throw new ArgumentException("Quantidade do estoque não pode ser negativa", nameof(quantidade));

    public void Desativar() => EstaAtivo = false;

    public void Ativar() => EstaAtivo = true;

    public bool EstaDisponivel(int quantidadeSolicitada) => EstaAtivo && QuantidadeEstoque >= quantidadeSolicitada;
}