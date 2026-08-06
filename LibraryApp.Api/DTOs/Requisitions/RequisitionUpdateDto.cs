using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Api.Dtos.Requisitions
{
    public class RequisitionUpdateDto
    {
        // We typically don't change the Book or Customer of an existing requisition record, 
        // mainly just the return status.

        [Required]
        public bool IsReturned { get; set; }
    }
}