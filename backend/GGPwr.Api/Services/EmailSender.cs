using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;

public class SmtpMailSender(IConfiguration config) : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var message = new MimeMessage();

    }
}