using System;
using System.Collections.Generic;
using System.Text;

namespace JoyGames.Core.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default);
    }
}
