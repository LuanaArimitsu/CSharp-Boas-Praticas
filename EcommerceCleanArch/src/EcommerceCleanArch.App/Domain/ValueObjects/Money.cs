namespace EcommerceCleanArch.Domain.ValueObjects;

public record Dinheiro(decimal Quantia, string Moeda = "BRL")
{
    public decimal Quantia { get; } = Quantia >= 0 ? Quantia : throw new ArgumentException("Quantia não pode ser negativa", nameof(Quantia));
    public string Moeda { get; } = ValidarMoeda(Moeda);

    private static string ValidarMoeda(string moeda) => moeda switch
    {
        null or "" => throw new ArgumentException("Moeda não pode ser nula ou vazia", nameof(moeda)),
        var m when string.IsNullOrWhiteSpace(m) => throw new ArgumentException("Moeda não pode ser nula ou vazia", nameof(moeda)),
        _ => moeda.ToUpperInvariant()
    };

    public static Dinheiro operator +(Dinheiro esquerda, Dinheiro direita) => esquerda.Moeda != direita.Moeda
        ? throw new InvalidOperationException("Não é possível somar moedas diferentes")
        : new(esquerda.Quantia + direita.Quantia, esquerda.Moeda);

    public static Dinheiro operator *(Dinheiro dinheiro, int quantidade) => new(dinheiro.Quantia * quantidade, dinheiro.Moeda);

    public override string ToString() => $"{Quantia:C} {Moeda}";
}