using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Domain.Factories;

// ✅ Factory Method Pattern - Encapsula lógica de criação de produtos
public static class FabricaProduto
{
    public static Produto CriarProdutoEletronico(string nome, Dinheiro preco)
    {
        return new Produto(
            nome: nome,
            descricao: $"Produto eletrônico: {nome}",
            preco: preco,
            quantidadeEstoque: 10,
            categoria: "Eletrônicos"
        );
    }
    
    public static Produto CriarProdutoLivro(string nome, Dinheiro preco)
    {
        return new Produto(
            nome: nome,
            descricao: $"Livro: {nome}",
            preco: preco,
            quantidadeEstoque: 50,
            categoria: "Livros"
        );
    }
    
    public static Produto CriarProdutoRoupa(string nome, Dinheiro preco)
    {
        return new Produto(
            nome: nome,
            descricao: $"Peça de roupa: {nome}",
            preco: preco,
            quantidadeEstoque: 25,
            categoria: "Roupas"
        );
    }
    
    // Factory method mais complexo
    public static Produto CriarProdutoPersonalizado(
        string nome, 
        string categoria, 
        Dinheiro preco, 
        int estoque = 0)
    {
        var descricao = categoria.ToLowerInvariant() switch
        {
            "eletrônicos" => $"Dispositivo eletrônico: {nome}",
            "livros" => $"Publicação: {nome}",
            "roupas" => $"Vestuário: {nome}",
            _ => $"Produto: {nome}"
        };
        
        return new Produto(nome, descricao, preco, estoque, categoria);
    }

    // Overloads para backward compatibility com Program.cs
    public static Produto CriarProdutoEletronico(string nome, string descricao, decimal preco, int quantidadeEstoque) =>
        new(nome, descricao, new Dinheiro(preco), quantidadeEstoque, "Eletrônicos");

    public static Produto CriarProdutoLivro(string nome, string descricao, decimal preco, int quantidadeEstoque) =>
        new(nome, descricao, new Dinheiro(preco), quantidadeEstoque, "Livros");

    public static Produto CriarProdutoRoupa(string nome, string descricao, decimal preco, int quantidadeEstoque) =>
        new(nome, descricao, new Dinheiro(preco), quantidadeEstoque, "Roupas");

    // Factory method com categoria dinâmica (backward compatibility)
    public static Produto CriarProduto(string categoria, string nome, string descricao, decimal preco, int quantidadeEstoque) =>
        categoria.ToLower() switch
        {
            "eletronicos" or "eletrônicos" => CriarProdutoEletronico(nome, new Dinheiro(preco)),
            "roupas" or "vestuario" or "vestuário" => CriarProdutoRoupa(nome, new Dinheiro(preco)),
            "livros" => CriarProdutoLivro(nome, new Dinheiro(preco)),
            _ => new Produto(nome, descricao, new Dinheiro(preco), quantidadeEstoque, categoria)
        };
}