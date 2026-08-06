using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApp.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required] 
        public string Title { get; set; } = string.Empty;

        public double Price { get; set; }

        [Required]
        public int AuthorId { get; set; }
        public Author? Author { get; set; }


        public enum BookCategory
        {
            [Display(Name = "Fiction")]
            Fiction = 1,

            [Display(Name = "Non Fiction")]
            NonFiction = 2,

            [Display(Name = "Science & Nature")]
            Science = 3,

            [Display(Name = "Technology")]
            Technology = 4,

            [Display(Name = "History")]
            History = 5,

            [Display(Name = "Biography")]
            Biography = 6
        }

        [Required(ErrorMessage = "Please select a category.")]
        [Display(Name = "Book Category")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid category.")]
        public BookCategory Category { get; set; }

        [Required]
        public int LibraryBranchId { get; set; }

        [Display(Name = "Branch")]
        public LibraryBranch? LibraryBranch { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Published Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime PublishedDate { get; set; }
    }
}