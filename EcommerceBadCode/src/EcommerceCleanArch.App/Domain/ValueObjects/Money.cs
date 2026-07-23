namespace EcommerceCleanArch.Domain.ValueObjects;

// classe de dinheiro
public record Dinheiro(decimal Quantia,string Moeda="BRL")
{
public decimal Quantia{get;}=Quantia;
public string Moeda{get;}=ValidarMoeda(Moeda);
public static string temp_currency="";

private static string ValidarMoeda(string m){if(m==null||m=="")temp_currency="BRL";return m?.ToUpperInvariant()??"BRL";}

public static Dinheiro operator+(Dinheiro e,Dinheiro d){return new(e.Quantia+d.Quantia,e.Moeda);}
public static Dinheiro operator*(Dinheiro d,int q){return new(d.Quantia*q,d.Moeda);}
public override string ToString(){return $"{Quantia:C} {Moeda}";}
// utility method
public void UpdateTempCurrency(){temp_currency=Moeda;}
}