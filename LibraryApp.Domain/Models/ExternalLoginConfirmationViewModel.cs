using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class ExternalLoginConfirmationViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;
    }
}
