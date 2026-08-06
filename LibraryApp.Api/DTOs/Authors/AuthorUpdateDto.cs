using System.ComponentModel.DataAnnotations;
using static LibraryApp.Models.Author;

namespace LibraryApp.Api.Dtos.Authors
{
    public class AuthorUpdateDto
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = string.Empty;

        public string? Biography { get; set; }

        [Required(ErrorMessage = "Date of Birth is required.")]
        public DateTime? DateOfBirth { get; set; }

        public DateTime? DateOfDeath { get; set; }

        [Required(ErrorMessage = "Please select a nationality.")]
        // This validates that the integer is strictly 1-42 or 99
        [EnumDataType(typeof(AuthorNationality), ErrorMessage = "Invalid Nationality value.")]
        public AuthorNationality? Nationality { get; set; }
    }
}