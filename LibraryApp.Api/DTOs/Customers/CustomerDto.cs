using System;
using System.Collections.Generic;

namespace LibraryApp.Api.Dtos.Customers
{
    public class CustomerDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        // The list of requisitions
        public ICollection<CustomerRequisitionDto> Requisitions { get; set; } = new List<CustomerRequisitionDto>();
    }

    public class CustomerRequisitionDto
    {
        public int Id { get; set; }
        public DateTime RequisitionDate { get; set; }
        public bool IsReturned { get; set; }

        // Nested Book (Using a simplified DTO to hide Branch)
        public CustomerBookDto? Book { get; set; }
    }

    public class CustomerBookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public double Price { get; set; }
        public string Category { get; set; } = string.Empty;
        // Notice: No LibraryBranchId or Branch object here!
    }
}