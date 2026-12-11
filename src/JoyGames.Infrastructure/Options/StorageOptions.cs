using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JoyGames.Infrastructure.Options
{
    public sealed class StorageOptions
    {
        public const string SectionName = "Storage";
        public string BasePath { get; set; } = "wwwroot/uploads";
        [Required]
        public IReadOnlyList<string> Extensions { get; set; } = [".jpg", ".jpeg", ".png", ".webp"];
    }
}
