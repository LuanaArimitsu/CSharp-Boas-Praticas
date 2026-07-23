using EcommerceCleanArch.Domain.Interfaces;

namespace EcommerceCleanArch.Application.Services;

/// <summary>
/// Extended notification service interface following ISP
/// Segregates different notification concerns
/// </summary>
public interface IExtendedNotificationService : IServicoNotificacao
{
    Task<bool> IsNotificationTypeSupported(string type);
    Task<string> GetEstimatedDeliveryTime(string type);
}

/// <summary>
/// Notification service following SOLID principles without Strategy pattern
/// SRP: Only handles notification sending
/// OCP: Extensible through inheritance (can add new notification types by extending)
/// LSP: Any implementation can substitute this one
/// ISP: Interface is focused on notification concerns only
/// DIP: Depends on logger abstraction
/// </summary>
public class SolidNotificationService : IExtendedNotificationService
{
    private readonly ILogger _logger;
    private readonly string _notificationType;
    private readonly NotificationConfiguration _config;

    /// <summary>
    /// Constructor with dependency injection (DIP compliance)
    /// </summary>
    public SolidNotificationService(ILogger logger, string notificationType = "email", NotificationConfiguration? config = null)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _notificationType = ValidateAndGetNotificationType(notificationType);
        _config = config ?? new NotificationConfiguration();
    }

    /// <summary>
    /// Sends notification following SRP - only notification sending responsibility
    /// </summary>
    public async Task EnviarNotificacao(string mensagem, string destinatario)
    {
        ValidateInput(mensagem, destinatario);

        _logger.LogInformation("Sending {NotificationType} notification to {Recipient}", 
            _notificationType, destinatario);

        try
        {
            await SendNotificationByType(mensagem, destinatario);
            
            _logger.LogInformation("Notification sent successfully: {NotificationType} to {Recipient}", 
                _notificationType, destinatario);
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to send {NotificationType} notification to {Recipient}: {Error}", 
                _notificationType, destinatario, ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Checks if notification type is supported (OCP - open for extension)
    /// </summary>
    public async Task<bool> IsNotificationTypeSupported(string type)
    {
        await Task.CompletedTask; // Simulate async operation
        
        var supportedTypes = GetSupportedNotificationTypes();
        var isSupported = supportedTypes.Contains(type?.ToLower());
        
        _logger.LogInformation("Notification type support check: {Type} = {Supported}", 
            type, isSupported);
        
        return isSupported;
    }

    /// <summary>
    /// Gets estimated delivery time for notification type
    /// </summary>
    public async Task<string> GetEstimatedDeliveryTime(string type)
    {
        await Task.CompletedTask; // Simulate async operation
        
        var deliveryTime = GetDeliveryTimeForType(type?.ToLower());
        
        _logger.LogInformation("Delivery time for {Type}: {DeliveryTime}", type, deliveryTime);
        
        return deliveryTime;
    }

    #region Private Methods (Internal implementation details)

    /// <summary>
    /// Sends notification based on configured type
    /// This method can be made virtual for OCP compliance (extensible through inheritance)
    /// </summary>
    protected virtual async Task SendNotificationByType(string message, string recipient)
    {
        // Clean switch statement - not using Strategy pattern but still maintainable
        switch (_notificationType)
        {
            case "email":
                await SendEmailNotificationAsync(message, recipient);
                break;
                
            case "sms":
                await SendSmsNotificationAsync(message, recipient);
                break;
                
            case "push":
                await SendPushNotificationAsync(message, recipient);
                break;
                
            case "whatsapp":
                await SendWhatsAppNotificationAsync(message, recipient);
                break;
                
            default:
                await SendDefaultNotificationAsync(message, recipient);
                break;
        }
    }

    /// <summary>
    /// Email notification implementation
    /// </summary>
    protected virtual async Task SendEmailNotificationAsync(string message, string recipient)
    {
        await Task.Delay(_config.EmailDelayMs);
        
        Console.WriteLine("📧 EMAIL NOTIFICATION");
        Console.WriteLine($"   To: {recipient}");
        Console.WriteLine($"   Subject: {_config.EmailSubject}");
        Console.WriteLine($"   Message: {message}");
        Console.WriteLine($"   Sent at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine();
    }

    /// <summary>
    /// SMS notification implementation
    /// </summary>
    protected virtual async Task SendSmsNotificationAsync(string message, string recipient)
    {
        await Task.Delay(_config.SmsDelayMs);
        
        var truncatedMessage = TruncateMessageForSms(message);
        
        Console.WriteLine("📱 SMS NOTIFICATION");
        Console.WriteLine($"   To: {recipient}");
        Console.WriteLine($"   Message: {truncatedMessage}");
        Console.WriteLine($"   Length: {truncatedMessage.Length}/{_config.SmsMaxLength}");
        Console.WriteLine($"   Sent at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine();
    }

    /// <summary>
    /// Push notification implementation
    /// </summary>
    protected virtual async Task SendPushNotificationAsync(string message, string recipient)
    {
        await Task.Delay(_config.PushDelayMs);
        
        Console.WriteLine("🔔 PUSH NOTIFICATION");
        Console.WriteLine($"   Device: {recipient}");
        Console.WriteLine($"   Title: {_config.PushTitle}");
        Console.WriteLine($"   Body: {message}");
        Console.WriteLine($"   Sent at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine();
    }

    /// <summary>
    /// WhatsApp notification implementation
    /// </summary>
    protected virtual async Task SendWhatsAppNotificationAsync(string message, string recipient)
    {
        await Task.Delay(_config.WhatsAppDelayMs);
        
        Console.WriteLine("💬 WHATSAPP NOTIFICATION");
        Console.WriteLine($"   To: {recipient}");
        Console.WriteLine($"   From: {_config.WhatsAppBusinessAccount}");
        Console.WriteLine($"   Message: {message}");
        Console.WriteLine($"   Sent at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine();
    }

    /// <summary>
    /// Default/fallback notification implementation
    /// </summary>
    protected virtual async Task SendDefaultNotificationAsync(string message, string recipient)
    {
        await Task.Delay(_config.DefaultDelayMs);
        
        Console.WriteLine("📢 DEFAULT NOTIFICATION");
        Console.WriteLine($"   Type: {_notificationType} (fallback to console)");
        Console.WriteLine($"   To: {recipient}");
        Console.WriteLine($"   Message: {message}");
        Console.WriteLine($"   Sent at: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine();
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Gets supported notification types (OCP - can be overridden to extend support)
    /// </summary>
    protected virtual string[] GetSupportedNotificationTypes()
    {
        return new[] { "email", "sms", "push", "whatsapp" };
    }

    /// <summary>
    /// Gets delivery time for specific notification type
    /// </summary>
    protected virtual string GetDeliveryTimeForType(string type)
    {
        return type switch
        {
            "email" => "1-5 minutes",
            "sms" => "Instant",
            "push" => "Instant",
            "whatsapp" => "1-2 minutes",
            _ => "Unknown"
        };
    }

    private static string ValidateAndGetNotificationType(string type)
    {
        if (string.IsNullOrWhiteSpace(type))
            return "email";
        
        return type.ToLower();
    }

    private static void ValidateInput(string message, string recipient)
    {
        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Message cannot be empty", nameof(message));
        
        if (string.IsNullOrWhiteSpace(recipient))
            throw new ArgumentException("Recipient cannot be empty", nameof(recipient));
    }

    private string TruncateMessageForSms(string message)
    {
        return message.Length > _config.SmsMaxLength 
            ? message.Substring(0, _config.SmsMaxLength - 3) + "..." 
            : message;
    }

    #endregion
}

/// <summary>
/// Configuration class following SRP - only handles notification configuration
/// </summary>
public class NotificationConfiguration
{
    public int EmailDelayMs { get; set; } = 100;
    public int SmsDelayMs { get; set; } = 80;
    public int PushDelayMs { get; set; } = 60;
    public int WhatsAppDelayMs { get; set; } = 120;
    public int DefaultDelayMs { get; set; } = 50;
    
    public string EmailSubject { get; set; } = "E-commerce Notification";
    public string PushTitle { get; set; } = "E-commerce Alert";
    public string WhatsAppBusinessAccount { get; set; } = "E-commerce Official";
    
    public int SmsMaxLength { get; set; } = 160;
}

/// <summary>
/// Email-specific notification service following LSP
/// Can substitute SolidNotificationService while maintaining contract
/// </summary>
public class EmailOnlyNotificationService : SolidNotificationService
{
    public EmailOnlyNotificationService(ILogger logger, NotificationConfiguration? config = null) 
        : base(logger, "email", config)
    {
    }

    /// <summary>
    /// Override to only support email (LSP compliant)
    /// </summary>
    protected override string[] GetSupportedNotificationTypes()
    {
        return new[] { "email" };
    }

    /// <summary>
    /// Override to always send email regardless of configured type
    /// </summary>
    protected override async Task SendNotificationByType(string message, string recipient)
    {
        await SendEmailNotificationAsync(message, recipient);
    }
}

/// <summary>
/// SMS-specific notification service following LSP
/// </summary>
public class SmsOnlyNotificationService : SolidNotificationService
{
    public SmsOnlyNotificationService(ILogger logger, NotificationConfiguration? config = null) 
        : base(logger, "sms", config)
    {
    }

    protected override string[] GetSupportedNotificationTypes()
    {
        return new[] { "sms" };
    }

    protected override async Task SendNotificationByType(string message, string recipient)
    {
        await SendSmsNotificationAsync(message, recipient);
    }
}