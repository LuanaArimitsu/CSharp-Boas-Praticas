using EcommerceCleanArch.Application.Interfaces;
using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Application.Services;

// ✅ Strategy Pattern - Context que usa as estratégias de notificação
public class ServicoNotificacaoStrategy : IServicoNotificacao
{
    private readonly Dictionary<string, IEstrategiaNotificacao> _estrategias;
    
    public ServicoNotificacaoStrategy()
    {
        _estrategias = new Dictionary<string, IEstrategiaNotificacao>
        {
            { "email", new EstrategiaEmail() },
            { "sms", new EstrategiaSMS() },
            { "whatsapp", new EstrategiaWhatsApp() },
            { "push", new EstrategiaPushNotification() }
        };
    }
    
    public async Task EnviarNotificacao(string mensagem, string destinatario)
    {
        // Usa estratégia padrão (email)
        await EnviarNotificacaoAsync("email", destinatario, mensagem);
    }
    
    public async Task EnviarNotificacaoAsync(string tipo, string destinatario, string mensagem)
    {
        if (_estrategias.TryGetValue(tipo.ToLowerInvariant(), out var estrategia))
        {
            Console.WriteLine($"🎯 Usando estratégia: {estrategia.GetType().Name}");
            await estrategia.EnviarAsync(destinatario, mensagem);
        }
        else
        {
            throw new ArgumentException($"Tipo de notificação '{tipo}' não suportado");
        }
    }
    
    // ✅ Método para adicionar novas estratégias dinamicamente
    public void AdicionarEstrategia(string tipo, IEstrategiaNotificacao estrategia)
    {
        _estrategias[tipo.ToLowerInvariant()] = estrategia;
        Console.WriteLine($"✅ Nova estratégia adicionada: {tipo} -> {estrategia.GetType().Name}");
    }
    
    // ✅ Método para demonstrar múltiplas estratégias
    public async Task EnviarMultiplasNotificacoesAsync(string destinatario, string mensagem, params string[] tipos)
    {
        Console.WriteLine($"📢 Enviando notificação para múltiplos canais: {string.Join(", ", tipos)}");
        var tarefas = tipos.Select(tipo => EnviarNotificacaoAsync(tipo, destinatario, mensagem));
        await Task.WhenAll(tarefas);
    }
    
    // ✅ Método para listar estratégias disponíveis
    public IEnumerable<string> ObterEstrategiasDisponiveis()
    {
        return _estrategias.Keys;
    }
}