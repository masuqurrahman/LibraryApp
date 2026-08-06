using System.ComponentModel.DataAnnotations;
using static LibraryApp.Models.LibraryBranch;

namespace LibraryApp.Api.Dtos.LibraryBranches
{
    public class LibraryBranchCreateDto
    {
        [Required(ErrorMessage = "Branch Name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Branch name must be between 3 and 100 characters")]
        public string BranchName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a location.")]
        // Strictly validates that the int matches a valid Enum value (1-10)
        [EnumDataType(typeof(BCLibraryLocation), ErrorMessage = "Please select a valid BC Library Location.")]
        public BCLibraryLocation Location { get; set; }
    }
}