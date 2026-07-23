using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Application.Services;

// Hardcoded notification service that violates Open/Closed Principle
// Adding new notification types requires modifying this class
public class HardcodedNotificationService : IServicoNotificacao
{
    private string _tipoNotificacao;
    private bool _isVerbose;
    private int _retryCount;
    private string _defaultSender;
    
    public HardcodedNotificationService(string tipo = "email", bool verbose = false, int retryCount = 3, string defaultSender = "system@ecommerce.com")
    {
        _tipoNotificacao = tipo;
        _isVerbose = verbose;
        _retryCount = retryCount;
        _defaultSender = defaultSender;
    }

    // Single method that handles all notification types with hardcoded if/else
    public async Task EnviarNotificacao(string mensagem, string destinatario)
    {
        await Task.Delay(50);
        
        // Hardcoded logic for different notification types - violates OCP
        if (_tipoNotificacao.ToLower() == "email")
        {
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Preparing email notification...");
            
            await Task.Delay(100);
            Console.WriteLine($"EMAIL enviado para {destinatario}: {mensagem}");
            Console.WriteLine($"From: {_defaultSender}");
            
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Email sent successfully");
        }
        else if (_tipoNotificacao.ToLower() == "sms")
        {
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Preparing SMS notification...");
            
            await Task.Delay(80);
            Console.WriteLine($"SMS enviado para {destinatario}: {mensagem}");
            Console.WriteLine($"From: {_defaultSender}");
            
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] SMS sent successfully");
        }
        else if (_tipoNotificacao.ToLower() == "push")
        {
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Preparing push notification...");
            
            await Task.Delay(60);
            Console.WriteLine($"PUSH NOTIFICATION enviado para {destinatario}: {mensagem}");
            Console.WriteLine($"App: EcommerceApp");
            
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Push notification sent successfully");
        }
        else if (_tipoNotificacao.ToLower() == "whatsapp")
        {
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Preparing WhatsApp notification...");
            
            await Task.Delay(120);
            Console.WriteLine($"WHATSAPP enviado para {destinatario}: {mensagem}");
            Console.WriteLine($"Business Account: {_defaultSender}");
            
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] WhatsApp message sent successfully");
        }
        else if (_tipoNotificacao.ToLower() == "slack")
        {
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Preparing Slack notification...");
            
            await Task.Delay(90);
            Console.WriteLine($"SLACK enviado para #{destinatario}: {mensagem}");
            Console.WriteLine($"Bot: {_defaultSender}");
            
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Slack message sent successfully");
        }
        else if (_tipoNotificacao.ToLower() == "teams")
        {
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Preparing Teams notification...");
            
            await Task.Delay(95);
            Console.WriteLine($"TEAMS enviado para {destinatario}: {mensagem}");
            Console.WriteLine($"Bot: EcommerceBot");
            
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Teams message sent successfully");
        }
        else if (_tipoNotificacao.ToLower() == "discord")
        {
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Preparing Discord notification...");
            
            await Task.Delay(85);
            Console.WriteLine($"DISCORD enviado para @{destinatario}: {mensagem}");
            Console.WriteLine($"Server: Ecommerce Notifications");
            
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Discord message sent successfully");
        }
        else if (_tipoNotificacao.ToLower() == "telegram")
        {
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Preparing Telegram notification...");
            
            await Task.Delay(70);
            Console.WriteLine($"TELEGRAM enviado para @{destinatario}: {mensagem}");
            Console.WriteLine($"Bot: @EcommerceNotificationBot");
            
            if (_isVerbose)
                Console.WriteLine($"[VERBOSE] Telegram message sent successfully");
        }
        else
        {
            // Default case - also hardcoded
            Console.WriteLine($"UNKNOWN NOTIFICATION TYPE '{_tipoNotificacao}' - defaulting to console");
            Console.WriteLine($"Console message for {destinatario}: {mensagem}");
        }
    }

    // Additional hardcoded methods that would require modification for new types
    public async Task EnviarNotificacaoComRetry(string mensagem, string destinatario)
    {
        for (int i = 0; i < _retryCount; i++)
        {
            try
            {
                await EnviarNotificacao(mensagem, destinatario);
                return;
            }
            catch (Exception ex)
            {
                if (i == _retryCount - 1)
                    throw;
                
                Console.WriteLine($"Retry {i + 1} failed: {ex.Message}");
                await Task.Delay(1000 * (i + 1));
            }
        }
    }

    public string GetNotificationCost(string tipo, int quantity)
    {
        // Hardcoded pricing logic - adding new types requires modifying this method
        if (tipo.ToLower() == "email")
        {
            return $"${quantity * 0.001:F3}";
        }
        else if (tipo.ToLower() == "sms")
        {
            return $"${quantity * 0.05:F2}";
        }
        else if (tipo.ToLower() == "push")
        {
            return $"${quantity * 0.0001:F4}";
        }
        else if (tipo.ToLower() == "whatsapp")
        {
            return $"${quantity * 0.02:F2}";
        }
        else if (tipo.ToLower() == "slack")
        {
            return "Free";
        }
        else if (tipo.ToLower() == "teams")
        {
            return "Free";
        }
        else if (tipo.ToLower() == "discord")
        {
            return "Free";
        }
        else if (tipo.ToLower() == "telegram")
        {
            return $"${quantity * 0.003:F3}";
        }
        else
        {
            return "Unknown cost";
        }
    }

    public bool ValidateNotificationType(string tipo)
    {
        // Hardcoded validation - requires modification for new types
        var validTypes = new[] { "email", "sms", "push", "whatsapp", "slack", "teams", "discord", "telegram" };
        return validTypes.Contains(tipo.ToLower());
    }

    public string GetDeliveryTime(string tipo)
    {
        // More hardcoded logic
        if (tipo.ToLower() == "email")
            return "1-5 minutes";
        else if (tipo.ToLower() == "sms")
            return "Instant";
        else if (tipo.ToLower() == "push")
            return "Instant";
        else if (tipo.ToLower() == "whatsapp")
            return "1-2 minutes";
        else if (tipo.ToLower() == "slack")
            return "Instant";
        else if (tipo.ToLower() == "teams")
            return "Instant";
        else if (tipo.ToLower() == "discord")
            return "Instant";
        else if (tipo.ToLower() == "telegram")
            return "Instant";
        else
            return "Unknown";
    }
}

// Legacy notification manager that uses hardcoded logic
public class LegacyNotificationManager
{
    private readonly HardcodedNotificationService _emailService;
    private readonly HardcodedNotificationService _smsService;
    private readonly HardcodedNotificationService _pushService;
    
    public LegacyNotificationManager()
    {
        _emailService = new HardcodedNotificationService("email", true);
        _smsService = new HardcodedNotificationService("sms", false);
        _pushService = new HardcodedNotificationService("push", false);
    }

    public async Task SendNotificationByType(string tipo, string mensagem, string destinatario)
    {
        // More hardcoded if/else logic
        if (tipo.ToLower() == "email")
        {
            await _emailService.EnviarNotificacao(mensagem, destinatario);
        }
        else if (tipo.ToLower() == "sms")
        {
            await _smsService.EnviarNotificacao(mensagem, destinatario);
        }
        else if (tipo.ToLower() == "push")
        {
            await _pushService.EnviarNotificacao(mensagem, destinatario);
        }
        else if (tipo.ToLower() == "all")
        {
            // Send to all types - hardcoded list
            await _emailService.EnviarNotificacao(mensagem, destinatario);
            await _smsService.EnviarNotificacao(mensagem, destinatario);
            await _pushService.EnviarNotificacao(mensagem, destinatario);
        }
        else
        {
            throw new InvalidOperationException($"Notification type '{tipo}' not supported");
        }
    }
}