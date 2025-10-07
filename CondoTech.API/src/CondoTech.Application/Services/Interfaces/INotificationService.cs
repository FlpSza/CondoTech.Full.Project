namespace CondoTech.Application.Services.Interfaces;

public interface INotificationService
{
    Task SendEmailAsync(string to, string subject, string body);
    Task SendWhatsAppAsync(string phoneNumber, string message);
    Task SendSmsAsync(string phoneNumber, string message);
}

