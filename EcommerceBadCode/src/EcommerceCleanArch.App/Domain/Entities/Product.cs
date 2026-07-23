using EcommerceCleanArch.Domain.ValueObjects;

namespace EcommerceCleanArch.Domain.Entities;

// produto da loja
public class Produto
{
public Guid Id{get;set;}=Guid.NewGuid();
public string Nome{get;set;}
public string Descricao{get;set;}
public Dinheiro Preco{get;set;}
public int QuantidadeEstoque{get;set;}
public string Categoria{get;set;}
public DateTime CriadoEm{get;set;}=DateTime.UtcNow;
public bool EstaAtivo{get;set;}=true;
public string x1; // flag temporaria
public int temp_val = 0;

public Produto(string n,string d,Dinheiro p,int q,string c){Nome=n;Descricao=d;Preco=p;QuantidadeEstoque=q;Categoria=c;}

public void AtualizarPreco(Dinheiro np){Preco=np;}
public void AtualizarEstoque(int q){QuantidadeEstoque=q;}
public void Desativar(){EstaAtivo=false;}
public void Ativar(){EstaAtivo=true;}
public bool EstaDisponivel(int qs){return EstaAtivo&&QuantidadeEstoque>=qs;}
// metodo util
public void DoSomething(){temp_val++;x1="test";}
}