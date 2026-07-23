using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Domain.Factories;

// ✅ Factory Method Pattern - Encapsula lógica de criação de clientes
public static class FabricaCliente
{
    public static Cliente CriarClienteRegular(string nome, Email email, string telefone, string endereco)
    {
        return new Cliente(nome, email, telefone, endereco);
    }
    
    public static Cliente CriarClienteCorporativo(string nomeEmpresa, Email emailCorporativo, string telefone, string endereco)
    {
        var nomeFormatado = $"Empresa: {nomeEmpresa}";
        return new Cliente(nomeFormatado, emailCorporativo, telefone, endereco);
    }
    
    public static Cliente CriarClienteVIP(string nome, Email email, string telefone, string endereco)
    {
        var cliente = new Cliente(nome, email, telefone, endereco);
        // Lógica adicional para cliente VIP poderia ser adicionada aqui
        return cliente;
    }

    // Mantém compatibilidade com métodos anteriores
    public static Cliente CriarClientePessoaFisica(string nome, string email, string telefone, string endereco) =>
        CriarClienteRegular(nome, new Email(email), telefone, endereco);

    public static Cliente CriarClientePessoaJuridica(string nomeEmpresa, string email, string telefone, string endereco) =>
        CriarClienteCorporativo(nomeEmpresa, new Email(email), telefone, endereco);
}