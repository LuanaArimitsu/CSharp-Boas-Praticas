using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Domain.Entities;

public class Cliente
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Nome { get; private set; }
    public Email Email { get; private set; }
    public string Telefone { get; private set; }
    public string Endereco { get; private set; }
    public DateTime CriadoEm { get; private set; } = DateTime.UtcNow;
    public bool EstaAtivo { get; private set; } = true;

    public Cliente(string nome, Email email, string telefone, string endereco)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome não pode ser nulo ou vazio", nameof(nome));
        ArgumentNullException.ThrowIfNull(email, nameof(email));
        if (string.IsNullOrWhiteSpace(telefone))
            throw new ArgumentException("Telefone não pode ser nulo ou vazio", nameof(telefone));
        if (string.IsNullOrWhiteSpace(endereco))
            throw new ArgumentException("Endereço não pode ser nulo ou vazio", nameof(endereco));

        Nome = nome;
        Email = email;
        Telefone = telefone;
        Endereco = endereco;
    }

    public void AtualizarEmail(Email novoEmail) => 
        Email = novoEmail ?? throw new ArgumentNullException(nameof(novoEmail));

    public void AtualizarEndereco(string novoEndereco) => 
        Endereco = !string.IsNullOrEmpty(novoEndereco) ? novoEndereco : throw new ArgumentNullException(nameof(novoEndereco));

    public void Desativar() => EstaAtivo = false;

    public void Ativar() => EstaAtivo = true;
}