
using KafalaHub.Core.Service;
using KafalaHub.infra.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace KafalaHub.infra.Service;

public class EmailService(
    IOptions<EmailSettings> options,
    IConfiguration configuration) : IEmailService
{
    private readonly EmailSettings settings = options.Value;

    public async Task SendEmailAsync(
        string to,
        string subject,
        string htmlBody)
    {
        var apiToken = configuration["Mailtrap:ApiToken"]
            ?? throw new InvalidOperationException(
                "Mailtrap API Token is missing.");

        using var client = new HttpClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", apiToken);

        var email = new
        {
            from = new
            {
                email = settings.FromEmail,
                name = "KafalaHub"
            },
            to = new[]
            {
                new { email = to }
            },
            subject = subject,
            html = htmlBody,
            category = "Password Reset"
        };

        var response = await client.PostAsJsonAsync(
            "https://sandbox.api.mailtrap.io/api/send/5111885",
            email);

        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"Mailtrap error: {response.StatusCode} - {responseBody}");
        }

        Console.WriteLine("Email sent to Mailtrap Sandbox successfully!");
    }
}


//using KafalaHub.Core.Service;
//using KafalaHub.infra.Settings;
//using MailKit;
//using MailKit.Net.Smtp;
//using MailKit.Security;
//using Microsoft.Extensions.Options;
//using MimeKit;

//namespace KafalaHub.infra.Service;

//public class EmailService(IOptions<EmailSettings> options) : IEmailService
//{
//    private readonly EmailSettings settings = options.Value;

//    public async Task SendEmailAsync(string to, string subject, string htmlBody)
//    {
//        var message = new MimeMessage();

//        message.From.Add(MailboxAddress.Parse(settings.FromEmail));
//        message.To.Add(MailboxAddress.Parse(to));
//        message.Subject = subject;

//        message.Body = new TextPart("html")
//        {
//            Text = htmlBody
//        };

//        using var client = new SmtpClient();

//        await client.ConnectAsync(settings.Host, 587, SecureSocketOptions.StartTls);
//        Console.WriteLine("Connected to Mailtrap successfully!");
//        await client.AuthenticateAsync(settings.Username, settings.Password);
//        await client.SendAsync(message);
//        await client.DisconnectAsync(true);
//    }
//}
