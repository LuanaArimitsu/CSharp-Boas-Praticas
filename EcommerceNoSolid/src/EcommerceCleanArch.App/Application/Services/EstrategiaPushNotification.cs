using EcommerceCleanArch.Application.Interfaces;

namespace EcommerceCleanArch.Application.Services;

// ✅ Strategy Pattern - Estratégia concreta para push notification
public class EstrategiaPushNotification : IEstrategiaNotificacao
{
    public async Task EnviarAsync(string destinatario, string mensagem)
    {
        Console.WriteLine($"🔔 PUSH enviado para {destinatario}: {mensagem}");
        await Task.Delay(25); // Simula envio
    }
}