using JoyGames.Core.Enums;

namespace JoyGames.Web.Models.ViewModels
{
    public sealed class UserItemViewModel
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string UserName { get; init; } = string.Empty;
        public UserRole UserRole { get; init; }
        public UserState UserState { get; init; }
    }
}
