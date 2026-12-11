using JoyGames.Core.Enums;

namespace JoyGames.Web.Models.ViewModels
{
    public sealed class UserAccessFormViewModel
    {
        public Guid Id { get; set; }
        public UserRole UserRole { get; set; }
        public UserState UserState { get; set; }
    }
}
