using EcommerceCleanArch.Application.Interfaces;

namespace EcommerceCleanArch.Application.Services;

// ✅ Strategy Pattern - Estratégia concreta para email
public class EstrategiaEmail : IEstrategiaNotificacao
{
    public async Task EnviarAsync(string destinatario, string mensagem)
    {
        Console.WriteLine($"📧 EMAIL enviado para {destinatario}: {mensagem}");
        await Task.Delay(100); // Simula envio
    }
}