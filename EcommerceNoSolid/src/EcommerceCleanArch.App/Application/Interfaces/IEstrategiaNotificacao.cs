namespace EcommerceCleanArch.Application.Interfaces;

// ✅ Strategy Pattern - Interface para estratégias de notificação
public interface IEstrategiaNotificacao
{
    Task EnviarAsync(string destinatario, string mensagem);
}