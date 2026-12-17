namespace KafalaHub.Core.Service;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string htmlBody);
}