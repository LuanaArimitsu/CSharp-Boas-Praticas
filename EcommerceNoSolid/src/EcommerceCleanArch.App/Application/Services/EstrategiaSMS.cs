using EcommerceCleanArch.Application.Interfaces;

namespace EcommerceCleanArch.Application.Services;

// ✅ Strategy Pattern - Estratégia concreta para SMS
public class EstrategiaSMS : IEstrategiaNotificacao
{
    public async Task EnviarAsync(string destinatario, string mensagem)
    {
        Console.WriteLine($"📱 SMS enviado para {destinatario}: {mensagem}");
        await Task.Delay(50); // Simula envio
    }
}