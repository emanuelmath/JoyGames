using System.ComponentModel.DataAnnotations;
using MailKit.Security;

namespace JoyGames.Infrastructure.Options;

public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";

    [Required]
    public string Host { get; set; } = string.Empty;

    [Range(1, 65535)]
    public int Port { get; set; } = 587;

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string SenderEmail { get; set; } = string.Empty;

    public string SenderName { get; set; } = "JoyGames";

    [Required]
    public string Password { get; set; } = string.Empty;

    public SecureSocketOptions Security { get; set; } = SecureSocketOptions.StartTls;
}