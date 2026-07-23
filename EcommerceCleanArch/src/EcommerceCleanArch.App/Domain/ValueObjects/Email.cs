namespace EcommerceCleanArch.Domain.ValueObjects;

public record Email(string Valor)
{
    public string Valor { get; } = ValidarEmail(Valor);

    private static string ValidarEmail(string email) => email switch
    {
        null or "" => throw new ArgumentException("Email não pode ser nulo ou vazio", nameof(email)),
        var e when string.IsNullOrWhiteSpace(e) => throw new ArgumentException("Email não pode ser nulo ou vazio", nameof(email)),
        var e when !EmailValido(e) => throw new ArgumentException("Formato de email inválido", nameof(email)),
        _ => email.ToLowerInvariant()
    };

    private static bool EmailValido(string email) => 
        email.Contains('@') && email.Contains('.') && 
        !email.StartsWith('@') && !email.EndsWith('@') &&
        email.IndexOf('@') < email.LastIndexOf('.');

    public static implicit operator string(Email email) => email.Valor;
    public static implicit operator Email(string email) => new(email);
}