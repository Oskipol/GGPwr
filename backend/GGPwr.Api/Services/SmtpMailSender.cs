using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;
using MailKit.Security;
using MailKit.Net.Smtp;

public class SmtpMailSender(IConfiguration config)
{
    public async Task SendAsync(string to, string subject, string body)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(config["Email:From"] ?? throw new InvalidOperationException("No Email:From")));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };

        using var client = new SmtpClient();
        await client.ConnectAsync(
            config["Email:Host"] ?? throw new InvalidOperationException("No Email:Host"),
            int.Parse(config["Email:Port"] ?? "587"),
            SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(
            config["Email:Username"] ?? throw new InvalidOperationException("No Email:Username"),
            config["Email:Password"] ?? throw new InvalidOperationException("No Email:Password"));
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}