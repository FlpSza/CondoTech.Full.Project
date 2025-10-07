using CondoTech.Application.Services.Interfaces;

namespace CondoTech.Application.Services.Implementations;

public class NotificationService : INotificationService
{
    public Task SendEmailAsync(string to, string subject, string body)
    {
        // Integração com SendGrid
        throw new NotImplementedException();
    }

    public Task SendWhatsAppAsync(string phoneNumber, string message)
    {
        // Integração com Twilio
        throw new NotImplementedException();
    }

    public Task SendSmsAsync(string phoneNumber, string message)
    {
        // Integração com Twilio
        throw new NotImplementedException();
    }
}

