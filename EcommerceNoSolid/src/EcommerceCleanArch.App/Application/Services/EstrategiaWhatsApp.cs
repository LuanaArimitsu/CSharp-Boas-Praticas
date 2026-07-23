using EcommerceCleanArch.Application.Interfaces;

namespace EcommerceCleanArch.Application.Services;

// ✅ Strategy Pattern - Estratégia concreta para WhatsApp
public class EstrategiaWhatsApp : IEstrategiaNotificacao
{
    public async Task EnviarAsync(string destinatario, string mensagem)
    {
        Console.WriteLine($"💬 WhatsApp enviado para {destinatario}: {mensagem}");
        await Task.Delay(75); // Simula envio
    }
}