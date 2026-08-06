using System;

namespace LibraryApp.Api.Dtos.Requisitions
{
    public class RequisitionDto
    {
        public int Id { get; set; }
        public DateTime RequisitionDate { get; set; }
        public bool IsReturned { get; set; }

        // Simplified Customer Info (No recursion)
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;

        // Simplified Book Info (No recursion)
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
    }
}