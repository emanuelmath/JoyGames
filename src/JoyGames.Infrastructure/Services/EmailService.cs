
using JoyGames.Core.Interfaces.Services;
using JoyGames.Infrastructure.Options;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace JoyGames.Infrastructure.Services
{
    public class EmailService(IOptions<SmtpOptions> options) : IEmailService
    {
        public async Task SendAsync(
            string toEmail,
            string subject,
            string body,
            CancellationToken cancellationToken = default)
        {
            var smtp = options.Value;

            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(
                smtp.SenderName,
                smtp.SenderEmail));

            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            email.Body = new BodyBuilder
            {
                HtmlBody = body
            }.ToMessageBody();

            using var client = new SmtpClient();

            await client.ConnectAsync(
                smtp.Host,
                smtp.Port,
                smtp.Security,      
                cancellationToken);

            await client.AuthenticateAsync(
                smtp.Username,       
                smtp.Password,
                cancellationToken);

            await client.SendAsync(
                email,
                cancellationToken: cancellationToken);

            await client.DisconnectAsync(
                true,
                cancellationToken);
        }
    }
}
