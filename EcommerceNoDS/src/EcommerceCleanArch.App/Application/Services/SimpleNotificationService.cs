using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Application.Services;

/// <summary>
/// Simple notification service with clean code but without Strategy pattern.
/// Demonstrates readable, maintainable code that violates Open/Closed Principle
/// but remains easy to understand and modify.
/// </summary>
public class SimpleNotificationService : IServicoNotificacao
{
    private readonly string _notificationType;
    private readonly bool _enableLogging;

    public SimpleNotificationService(string notificationType = "email", bool enableLogging = true)
    {
        _notificationType = notificationType?.ToLower() ?? "email";
        _enableLogging = enableLogging;
    }

    /// <summary>
    /// Sends notification using the configured type
    /// Clean implementation but violates Open/Closed Principle
    /// </summary>
    public async Task EnviarNotificacao(string mensagem, string destinatario)
    {
        if (string.IsNullOrWhiteSpace(mensagem))
            throw new ArgumentException("Message cannot be empty", nameof(mensagem));
        
        if (string.IsNullOrWhiteSpace(destinatario))
            throw new ArgumentException("Recipient cannot be empty", nameof(destinatario));

        if (_enableLogging)
        {
            LogNotificationStart(_notificationType, destinatario);
        }

        // Clean but non-extensible implementation
        switch (_notificationType)
        {
            case "email":
                await SendEmailNotificationAsync(mensagem, destinatario);
                break;
                
            case "sms":
                await SendSmsNotificationAsync(mensagem, destinatario);
                break;
                
            case "push":
                await SendPushNotificationAsync(mensagem, destinatario);
                break;
                
            case "whatsapp":
                await SendWhatsAppNotificationAsync(mensagem, destinatario);
                break;
                
            default:
                await SendDefaultNotificationAsync(mensagem, destinatario);
                break;
        }

        if (_enableLogging)
        {
            LogNotificationComplete(_notificationType, destinatario);
        }
    }

    /// <summary>
    /// Sends email notification with proper formatting
    /// </summary>
    private static async Task SendEmailNotificationAsync(string message, string recipient)
    {
        await Task.Delay(100); // Simulate email sending delay
        
        Console.WriteLine("📧 EMAIL NOTIFICATION");
        Console.WriteLine($"   To: {recipient}");
        Console.WriteLine($"   Subject: E-commerce Notification");
        Console.WriteLine($"   Message: {message}");
        Console.WriteLine($"   Sent at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine();
    }

    /// <summary>
    /// Sends SMS notification with character limit handling
    /// </summary>
    private static async Task SendSmsNotificationAsync(string message, string recipient)
    {
        await Task.Delay(80); // Simulate SMS sending delay
        
        // SMS has character limits - clean handling
        var truncatedMessage = message.Length > 160 
            ? message.Substring(0, 157) + "..." 
            : message;
        
        Console.WriteLine("📱 SMS NOTIFICATION");
        Console.WriteLine($"   To: {recipient}");
        Console.WriteLine($"   Message: {truncatedMessage}");
        Console.WriteLine($"   Characters: {truncatedMessage.Length}/160");
        Console.WriteLine($"   Sent at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine();
    }

    /// <summary>
    /// Sends push notification with platform-specific formatting
    /// </summary>
    private static async Task SendPushNotificationAsync(string message, string recipient)
    {
        await Task.Delay(60); // Simulate push notification delay
        
        Console.WriteLine("🔔 PUSH NOTIFICATION");
        Console.WriteLine($"   Device: {recipient}");
        Console.WriteLine($"   Title: E-commerce Alert");
        Console.WriteLine($"   Body: {message}");
        Console.WriteLine($"   Badge: 1");
        Console.WriteLine($"   Sent at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine();
    }

    /// <summary>
    /// Sends WhatsApp notification with business account formatting
    /// </summary>
    private static async Task SendWhatsAppNotificationAsync(string message, string recipient)
    {
        await Task.Delay(120); // Simulate WhatsApp API delay
        
        Console.WriteLine("💬 WHATSAPP NOTIFICATION");
        Console.WriteLine($"   To: {recipient}");
        Console.WriteLine($"   From: E-commerce Business Account");
        Console.WriteLine($"   Message: {message}");
        Console.WriteLine($"   Type: Business Message");
        Console.WriteLine($"   Sent at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine();
    }

    /// <summary>
    /// Default notification fallback with clear messaging
    /// </summary>
    private async Task SendDefaultNotificationAsync(string message, string recipient)
    {
        await Task.Delay(50); // Simulate processing delay
        
        Console.WriteLine("📢 DEFAULT NOTIFICATION");
        Console.WriteLine($"   Type: {_notificationType} (using console fallback)");
        Console.WriteLine($"   To: {recipient}");
        Console.WriteLine($"   Message: {message}");
        Console.WriteLine($"   Sent at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine();
    }

    /// <summary>
    /// Clean logging implementation without complex infrastructure
    /// </summary>
    private static void LogNotificationStart(string type, string recipient)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        Console.WriteLine($"[{timestamp}] Starting {type} notification to {recipient}");
    }

    /// <summary>
    /// Completion logging with timing information
    /// </summary>
    private static void LogNotificationComplete(string type, string recipient)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        Console.WriteLine($"[{timestamp}] Completed {type} notification to {recipient}");
    }

    /// <summary>
    /// Utility method to get supported notification types
    /// Clean but violates Open/Closed (needs modification for new types)
    /// </summary>
    public static List<string> GetSupportedTypes()
    {
        return new List<string> { "email", "sms", "push", "whatsapp" };
    }

    /// <summary>
    /// Validates if a notification type is supported
    /// </summary>
    public static bool IsTypeSupported(string type)
    {
        return GetSupportedTypes().Contains(type?.ToLower());
    }

    /// <summary>
    /// Gets estimated delivery time for notification type
    /// Clean implementation but requires modification for new types
    /// </summary>
    public static string GetEstimatedDeliveryTime(string type)
    {
        return type?.ToLower() switch
        {
            "email" => "1-5 minutes",
            "sms" => "Instant",
            "push" => "Instant", 
            "whatsapp" => "1-2 minutes",
            _ => "Unknown"
        };
    }

    /// <summary>
    /// Gets cost estimation for notification type
    /// </summary>
    public static decimal GetEstimatedCost(string type, int quantity = 1)
    {
        var unitCost = type?.ToLower() switch
        {
            "email" => 0.001m,
            "sms" => 0.05m,
            "push" => 0.0001m,
            "whatsapp" => 0.02m,
            _ => 0m
        };

        return unitCost * quantity;
    }
}

/// <summary>
/// Multi-type notification service that can send to multiple channels
/// Violates Single Responsibility but provides useful functionality
/// </summary>
public class MultiChannelNotificationService
{
    private readonly bool _enableLogging;
    private readonly List<SimpleNotificationService> _services;

    public MultiChannelNotificationService(bool enableLogging = true)
    {
        _enableLogging = enableLogging;
        
        // Initialize all supported notification services
        _services = new List<SimpleNotificationService>
        {
            new SimpleNotificationService("email", enableLogging),
            new SimpleNotificationService("sms", enableLogging),
            new SimpleNotificationService("push", enableLogging)
        };
    }

    /// <summary>
    /// Sends notification to all configured channels
    /// Clean implementation but couples multiple responsibilities
    /// </summary>
    public async Task SendToAllChannelsAsync(string message, string emailRecipient, string phoneRecipient, string deviceId)
    {
        if (_enableLogging)
        {
            Console.WriteLine($"📡 Sending multi-channel notification: {message}");
        }

        var tasks = new List<Task>
        {
            _services[0].EnviarNotificacao(message, emailRecipient),
            _services[1].EnviarNotificacao(message, phoneRecipient), 
            _services[2].EnviarNotificacao(message, deviceId)
        };

        await Task.WhenAll(tasks);

        if (_enableLogging)
        {
            Console.WriteLine("✅ Multi-channel notification completed");
        }
    }

    /// <summary>
    /// Sends notification to specific channels
    /// </summary>
    public async Task SendToSpecificChannelsAsync(string message, Dictionary<string, string> recipients)
    {
        var tasks = new List<Task>();

        foreach (var recipient in recipients)
        {
            var service = _services.FirstOrDefault(s => s.GetType().Name.Contains(recipient.Key, StringComparison.OrdinalIgnoreCase));
            if (service != null)
            {
                tasks.Add(service.EnviarNotificacao(message, recipient.Value));
            }
        }

        await Task.WhenAll(tasks);
    }
}