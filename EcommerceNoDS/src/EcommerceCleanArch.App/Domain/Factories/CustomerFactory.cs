using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Domain.Factories;

public static class FabricaCliente
{
    public static Cliente CriarClientePessoaFisica(string nome, string email, string telefone, string endereco) =>
        new(nome, new Email(email), telefone, endereco);

    public static Cliente CriarClientePessoaJuridica(string nomeEmpresa, string email, string telefone, string endereco) =>
        new($"Empresa: {nomeEmpresa}", new Email(email), telefone, endereco);
}