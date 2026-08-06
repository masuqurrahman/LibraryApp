using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Dtos.Customers
{
    public class CustomerUpdateDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        public string? Phone { get; set; }

        // We will validate the length manually in the controller if the user actually types something.
        [StringLength(100)]
        public string? NewPassword { get; set; }
    }
}