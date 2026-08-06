using System.Collections.Generic;
using static LibraryApp.Models.LibraryBranch; // For BCLibraryLocation enum

namespace LibraryApp.Api.Dtos.LibraryBranches
{
    public class LibraryBranchDto
    {
        public int Id { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty; // Returning string name is friendlier than int ID

        // List of books at this branch
        public ICollection<BranchBookDto> Books { get; set; } = new List<BranchBookDto>();
    }

    // Simplified Book DTO (No circular reference back to Branch)
    public class BranchBookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public double Price { get; set; }
        public string Category { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty; // Helpful context
    }
}