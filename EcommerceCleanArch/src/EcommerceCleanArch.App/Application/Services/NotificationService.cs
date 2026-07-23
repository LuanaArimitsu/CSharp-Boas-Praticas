using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Application.Services;

public class ServicoNotificacaoEmail : IServicoNotificacao
{
    public async Task EnviarNotificacao(string mensagem, string destinatario)
    {
        await Task.Delay(100);
        Console.WriteLine($"EMAIL enviado para {destinatario}: {mensagem}");
    }
}

public class ServicoNotificacaoSms : IServicoNotificacao
{
    public async Task EnviarNotificacao(string mensagem, string destinatario)
    {
        await Task.Delay(100);
        Console.WriteLine($"SMS enviado para {destinatario}: {mensagem}");
    }
}

public class EstrategiaNotificacao
{
    private readonly Dictionary<string, IServicoNotificacao> _estrategias = new()
    {
        { "email", new ServicoNotificacaoEmail() },
        { "sms", new ServicoNotificacaoSms() }
    };

    public async Task EnviarNotificacao(string tipo, string mensagem, string destinatario)
    {
        if (_estrategias.TryGetValue(tipo.ToLower(), out var servico))
        {
            await servico.EnviarNotificacao(mensagem, destinatario);
        }
        else
        {
            throw new InvalidOperationException($"Tipo de notificação '{tipo}' não suportado");
        }
    }
}