using EcommerceCleanArch.Domain.Entities;
using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Application.Services;

// Service that removes Factory pattern and uses direct object instantiation
// This violates the Factory pattern and makes object creation logic scattered
public class DirectInstantiationService
{
    // Direct product creation without factory - scattered logic
    public Produto CreateElectronicsProduct(string nome, string descricao, decimal preco, int estoque)
    {
        // Hardcoded category and validation mixed with creation
        if (string.IsNullOrEmpty(nome))
            throw new ArgumentException("Electronics product name cannot be empty");
        
        if (preco < 10)
            throw new ArgumentException("Electronics products must cost at least $10");
        
        // Direct instantiation with hardcoded category
        var produto = new Produto(nome, descricao, new Dinheiro(preco), estoque, "Eletrônicos");
        
        // Additional electronics-specific logic scattered here
        if (nome.ToLower().Contains("smartphone") || nome.ToLower().Contains("laptop"))
        {
            // Special handling for high-tech items
            Console.WriteLine($"High-tech electronics product created: {nome}");
        }
        
        return produto;
    }

    public Produto CreateClothingProduct(string nome, string descricao, decimal preco, int estoque)
    {
        // Different validation rules hardcoded in each method
        if (string.IsNullOrEmpty(nome))
            throw new ArgumentException("Clothing product name cannot be empty");
        
        if (preco < 5)
            throw new ArgumentException("Clothing products must cost at least $5");
        
        // Direct instantiation with different category
        var produto = new Produto(nome, descricao, new Dinheiro(preco), estoque, "Roupas");
        
        // Clothing-specific logic scattered here
        if (nome.ToLower().Contains("camisa") || nome.ToLower().Contains("calça"))
        {
            Console.WriteLine($"Basic clothing item created: {nome}");
        }
        
        return produto;
    }

    public Produto CreateBookProduct(string nome, string descricao, decimal preco, int estoque)
    {
        // Yet another set of hardcoded validation rules
        if (string.IsNullOrEmpty(nome))
            throw new ArgumentException("Book name cannot be empty");
        
        if (preco < 1)
            throw new ArgumentException("Books must cost at least $1");
        
        // Direct instantiation
        var produto = new Produto(nome, descricao, new Dinheiro(preco), estoque, "Livros");
        
        // Book-specific logic scattered here
        if (descricao.ToLower().Contains("programming") || descricao.ToLower().Contains("technology"))
        {
            Console.WriteLine($"Technical book created: {nome}");
        }
        
        return produto;
    }

    public Produto CreateSportsProduct(string nome, string descricao, decimal preco, int estoque)
    {
        // More scattered validation
        if (string.IsNullOrEmpty(nome))
            throw new ArgumentException("Sports product name cannot be empty");
        
        if (preco < 3)
            throw new ArgumentException("Sports products must cost at least $3");
        
        var produto = new Produto(nome, descricao, new Dinheiro(preco), estoque, "Esportes");
        
        // Sports-specific logic
        if (nome.ToLower().Contains("ball") || nome.ToLower().Contains("bola"))
        {
            Console.WriteLine($"Ball sports product created: {nome}");
        }
        
        return produto;
    }

    public Produto CreateHomeProduct(string nome, string descricao, decimal preco, int estoque)
    {
        // Inconsistent validation rules
        if (string.IsNullOrEmpty(nome))
            throw new ArgumentException("Home product name cannot be empty");
        
        if (preco < 2)
            throw new ArgumentException("Home products must cost at least $2");
        
        var produto = new Produto(nome, descricao, new Dinheiro(preco), estoque, "Casa");
        
        // Home-specific logic
        if (nome.ToLower().Contains("kitchen") || nome.ToLower().Contains("cozinha"))
        {
            Console.WriteLine($"Kitchen product created: {nome}");
        }
        
        return produto;
    }

    // Generic product creation with hardcoded category logic
    public Produto CreateProductByCategory(string categoria, string nome, string descricao, decimal preco, int estoque)
    {
        // Giant if/else chain instead of factory pattern
        if (categoria.ToLower() == "eletronicos" || categoria.ToLower() == "eletrônicos")
        {
            return CreateElectronicsProduct(nome, descricao, preco, estoque);
        }
        else if (categoria.ToLower() == "roupas" || categoria.ToLower() == "vestuario")
        {
            return CreateClothingProduct(nome, descricao, preco, estoque);
        }
        else if (categoria.ToLower() == "livros")
        {
            return CreateBookProduct(nome, descricao, preco, estoque);
        }
        else if (categoria.ToLower() == "esportes")
        {
            return CreateSportsProduct(nome, descricao, preco, estoque);
        }
        else if (categoria.ToLower() == "casa")
        {
            return CreateHomeProduct(nome, descricao, preco, estoque);
        }
        else
        {
            // Default case with minimal validation
            if (string.IsNullOrEmpty(nome))
                throw new ArgumentException("Product name cannot be empty");
            
            return new Produto(nome, descricao, new Dinheiro(preco), estoque, categoria);
        }
    }

    // Direct customer creation without factory pattern
    public Cliente CreateIndividualCustomer(string nome, string email, string telefone, string endereco)
    {
        // Validation logic scattered in each method
        if (string.IsNullOrEmpty(nome))
            throw new ArgumentException("Individual customer name cannot be empty");
        
        if (string.IsNullOrEmpty(email) || !email.Contains("@"))
            throw new ArgumentException("Valid email is required for individual customers");
        
        if (string.IsNullOrEmpty(telefone))
            throw new ArgumentException("Phone is required for individual customers");
        
        // Direct instantiation with individual-specific logic
        var cliente = new Cliente(nome, new Email(email), telefone, endereco);
        
        // Individual customer specific logic scattered here
        Console.WriteLine($"Individual customer created: {nome}");
        
        return cliente;
    }

    public Cliente CreateCorporateCustomer(string nomeEmpresa, string email, string telefone, string endereco)
    {
        // Different validation rules for corporate customers
        if (string.IsNullOrEmpty(nomeEmpresa))
            throw new ArgumentException("Company name cannot be empty");
        
        if (string.IsNullOrEmpty(email) || !email.Contains("@") || !email.Contains("."))
            throw new ArgumentException("Valid corporate email is required");
        
        if (string.IsNullOrEmpty(telefone) || telefone.Length < 10)
            throw new ArgumentException("Valid corporate phone is required");
        
        // Direct instantiation with corporate prefix hardcoded
        var cliente = new Cliente($"Empresa: {nomeEmpresa}", new Email(email), telefone, endereco);
        
        // Corporate customer specific logic scattered here
        Console.WriteLine($"Corporate customer created: {nomeEmpresa}");
        
        return cliente;
    }

    public Cliente CreateVIPCustomer(string nome, string email, string telefone, string endereco)
    {
        // VIP-specific validation and creation
        if (string.IsNullOrEmpty(nome))
            throw new ArgumentException("VIP customer name cannot be empty");
        
        if (!email.Contains("@") || email.Length < 5)
            throw new ArgumentException("VIP customers need valid email");
        
        // Direct instantiation with VIP prefix
        var cliente = new Cliente($"VIP: {nome}", new Email(email), telefone, endereco);
        
        Console.WriteLine($"VIP customer created: {nome}");
        
        return cliente;
    }

    // Method that demonstrates the problems of not using Factory pattern
    public Cliente CreateCustomerByType(string tipo, string nome, string email, string telefone, string endereco)
    {
        // More hardcoded if/else logic instead of factory
        if (tipo.ToLower() == "individual" || tipo.ToLower() == "pessoa fisica")
        {
            return CreateIndividualCustomer(nome, email, telefone, endereco);
        }
        else if (tipo.ToLower() == "corporate" || tipo.ToLower() == "empresa")
        {
            return CreateCorporateCustomer(nome, email, telefone, endereco);
        }
        else if (tipo.ToLower() == "vip")
        {
            return CreateVIPCustomer(nome, email, telefone, endereco);
        }
        else
        {
            // Default case
            return new Cliente(nome, new Email(email), telefone, endereco);
        }
    }

    // Utility methods that show the problems of scattered object creation logic
    public List<Produto> CreateProductBatch(List<(string categoria, string nome, string descricao, decimal preco, int estoque)> produtos)
    {
        var result = new List<Produto>();
        
        foreach (var (categoria, nome, descricao, preco, estoque) in produtos)
        {
            // Repetitive validation and creation logic
            if (categoria.ToLower() == "eletronicos")
            {
                if (preco < 10) throw new ArgumentException("Electronics too cheap");
                result.Add(new Produto(nome, descricao, new Dinheiro(preco), estoque, "Eletrônicos"));
            }
            else if (categoria.ToLower() == "roupas")
            {
                if (preco < 5) throw new ArgumentException("Clothing too cheap");
                result.Add(new Produto(nome, descricao, new Dinheiro(preco), estoque, "Roupas"));
            }
            else if (categoria.ToLower() == "livros")
            {
                if (preco < 1) throw new ArgumentException("Book too cheap");
                result.Add(new Produto(nome, descricao, new Dinheiro(preco), estoque, "Livros"));
            }
            else
            {
                result.Add(new Produto(nome, descricao, new Dinheiro(preco), estoque, categoria));
            }
        }
        
        return result;
    }

    public bool ValidateProductCreationData(string categoria, string nome, decimal preco)
    {
        // Validation logic duplicated and scattered
        if (categoria.ToLower() == "eletronicos")
        {
            return !string.IsNullOrEmpty(nome) && preco >= 10;
        }
        else if (categoria.ToLower() == "roupas")
        {
            return !string.IsNullOrEmpty(nome) && preco >= 5;
        }
        else if (categoria.ToLower() == "livros")
        {
            return !string.IsNullOrEmpty(nome) && preco >= 1;
        }
        else
        {
            return !string.IsNullOrEmpty(nome) && preco > 0;
        }
    }
}