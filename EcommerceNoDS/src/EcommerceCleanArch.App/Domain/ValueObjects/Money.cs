namespace EcommerceCleanArch.Domain.ValueObjects;

/// <summary>
/// Objeto de valor Money com implementação limpa
/// Demonstra objeto de valor imutável sem padrões complexos
/// </summary>
public record Dinheiro(decimal Quantia, string Moeda = "BRL")
{
    public decimal Quantia { get; } = ValidateAndGetAmount(Quantia);
    public string Moeda { get; } = ValidateAndGetCurrency(Moeda);

    /// <summary>
    /// Valida e retorna a quantia
    /// </summary>
    private static decimal ValidateAndGetAmount(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative", nameof(amount));
        
        return amount;
    }

    /// <summary>
    /// Valida e retorna a moeda
    /// </summary>
    private static string ValidateAndGetCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            return "BRL";
        
        return currency.ToUpperInvariant();
    }

    /// <summary>
    /// Soma duas quantias de dinheiro (apenas mesma moeda)
    /// </summary>
    public static Dinheiro operator +(Dinheiro esquerda, Dinheiro direita)
    {
        ValidateCurrenciesMatch(esquerda, direita);
        return new Dinheiro(esquerda.Quantia + direita.Quantia, esquerda.Moeda);
    }

    /// <summary>
    /// Subtrai duas quantias de dinheiro (apenas mesma moeda)
    /// </summary>
    public static Dinheiro operator -(Dinheiro esquerda, Dinheiro direita)
    {
        ValidateCurrenciesMatch(esquerda, direita);
        
        var result = esquerda.Quantia - direita.Quantia;
        if (result < 0)
            throw new InvalidOperationException("Subtraction result cannot be negative");
        
        return new Dinheiro(result, esquerda.Moeda);
    }

    /// <summary>
    /// Multiplies money by a quantity
    /// </summary>
    public static Dinheiro operator *(Dinheiro dinheiro, int quantidade)
    {
        if (quantidade < 0)
            throw new ArgumentException("Quantity cannot be negative", nameof(quantidade));
        
        return new Dinheiro(dinheiro.Quantia * quantidade, dinheiro.Moeda);
    }

    /// <summary>
    /// Multiplies money by a decimal factor
    /// </summary>
    public static Dinheiro operator *(Dinheiro dinheiro, decimal fator)
    {
        if (fator < 0)
            throw new ArgumentException("Factor cannot be negative", nameof(fator));
        
        return new Dinheiro(dinheiro.Quantia * fator, dinheiro.Moeda);
    }


    /// <summary>
    /// Compares two money amounts (same currency only)
    /// </summary>
    public static bool operator >(Dinheiro esquerda, Dinheiro direita)
    {
        ValidateCurrenciesMatch(esquerda, direita);
        return esquerda.Quantia > direita.Quantia;
    }

    /// <summary>
    /// Compares two money amounts (same currency only)
    /// </summary>
    public static bool operator <(Dinheiro esquerda, Dinheiro direita)
    {
        ValidateCurrenciesMatch(esquerda, direita);
        return esquerda.Quantia < direita.Quantia;
    }

    /// <summary>
    /// Formats money as currency string
    /// </summary>
    public override string ToString()
    {
        return $"{Quantia:C} {Moeda}";
    }

    /// <summary>
    /// Creates zero money in specified currency
    /// </summary>
    public static Dinheiro Zero(string currency = "BRL")
    {
        return new Dinheiro(0, currency);
    }

    /// <summary>
    /// Checks if the amount is zero
    /// </summary>
    public bool IsZero => Quantia == 0;

    /// <summary>
    /// Converts to different currency (simplified - would need exchange rates in real system)
    /// </summary>
    public Dinheiro ConvertTo(string newCurrency, decimal exchangeRate = 1.0m)
    {
        if (string.IsNullOrWhiteSpace(newCurrency))
            throw new ArgumentException("Currency is required", nameof(newCurrency));
        
        if (exchangeRate <= 0)
            throw new ArgumentException("Exchange rate must be positive", nameof(exchangeRate));
        
        return new Dinheiro(Quantia * exchangeRate, newCurrency);
    }

    /// <summary>
    /// Validates that two money amounts have the same currency
    /// </summary>
    private static void ValidateCurrenciesMatch(Dinheiro esquerda, Dinheiro direita)
    {
        ArgumentNullException.ThrowIfNull(esquerda, nameof(esquerda));
        ArgumentNullException.ThrowIfNull(direita, nameof(direita));
        
        if (esquerda.Moeda != direita.Moeda)
            throw new InvalidOperationException($"Cannot perform operation on different currencies: {esquerda.Moeda} and {direita.Moeda}");
    }
}