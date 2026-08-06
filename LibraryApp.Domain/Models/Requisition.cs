using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApp.Models
{
    public class Requisition
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Member")]
        public int CustomerId { get; set; }

        [Display(Name = "Member")]
        public Customer? Customer { get; set; }

        [Required]
        [Display(Name = "Book")]
        public int BookId { get; set; }

        [Display(Name = "Book")]
        public Book? Book { get; set; }

        [Display(Name = "Requisition Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime RequisitionDate { get; set; } = DateTime.Now;

        [Display(Name = "Is Returned")]
        public bool IsReturned { get; set; } = false;
    }
}
