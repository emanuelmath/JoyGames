using JoyGames.Core.Enums;

namespace JoyGames.Web.Models.ViewModels
{
    public sealed class ContactItemViewModel
    {
        public Guid Id { get; init; }
        public string Email { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public ContactState State { get; init; }
        public DateTime SentAt { get; init; }
    }
}
