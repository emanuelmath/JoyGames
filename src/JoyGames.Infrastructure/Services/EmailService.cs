using JoyGames.Core.Interfaces.Services;
using JoyGames.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace JoyGames.Infrastructure.Services
{
    public class EmailService(IOptions<SmtpOptions> options) : IEmailService
    {
        public async Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
