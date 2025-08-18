using CopticLibrary.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace CopticLibraryControlPanel.ViewModels
{
    public class AuthorVM
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string FirstName { get; set; } = null!;
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string LastName { get; set; } = null!;
        public string? Biography { get; set; }
        public string? ProfileImageURL { get; set; }

    }
}
