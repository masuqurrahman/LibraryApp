using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Dtos.Requisitions
{
    public class RequisitionCreateDto
    {
        [Required(ErrorMessage = "Customer is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Customer ID")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Book is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Book ID")]
        public int BookId { get; set; }

        // RequisitionDate is handled by the server (DateTime.Now)
        // IsReturned defaults to false
    }
}