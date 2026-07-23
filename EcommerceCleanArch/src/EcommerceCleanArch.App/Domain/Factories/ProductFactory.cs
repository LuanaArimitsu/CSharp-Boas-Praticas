using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Domain.Factories;

public static class FabricaProduto
{
    public static Produto CriarProdutoEletronico(string nome, string descricao, decimal preco, int quantidadeEstoque) =>
        new(nome, descricao, new Dinheiro(preco), quantidadeEstoque, "Eletrônicos");

    public static Produto CriarProdutoRoupa(string nome, string descricao, decimal preco, int quantidadeEstoque) =>
        new(nome, descricao, new Dinheiro(preco), quantidadeEstoque, "Roupas");

    public static Produto CriarProdutoLivro(string nome, string descricao, decimal preco, int quantidadeEstoque) =>
        new(nome, descricao, new Dinheiro(preco), quantidadeEstoque, "Livros");

    public static Produto CriarProduto(string categoria, string nome, string descricao, decimal preco, int quantidadeEstoque) =>
        categoria.ToLower() switch
        {
            "eletronicos" or "eletrônicos" => CriarProdutoEletronico(nome, descricao, preco, quantidadeEstoque),
            "roupas" or "vestuario" or "vestuário" => CriarProdutoRoupa(nome, descricao, preco, quantidadeEstoque),
            "livros" => CriarProdutoLivro(nome, descricao, preco, quantidadeEstoque),
            _ => new Produto(nome, descricao, new Dinheiro(preco), quantidadeEstoque, categoria)
        };
}