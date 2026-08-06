using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Dtos.Books
{
    public class BookCreateDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 999999)]
        public decimal Price { get; set; }

        [Required]
        public int AuthorId { get; set; }

        [Required]
        public int LibraryBranchId { get; set; }

        [Required]
        public DateTime PublishedDate { get; set; }

        [Required]
        [Range(1, 6)]
        public int Category { get; set; }
    }
}
