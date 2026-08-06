using System.ComponentModel.DataAnnotations;
using static LibraryApp.Models.LibraryBranch;

namespace LibraryApp.Api.Dtos.LibraryBranches
{
    public class LibraryBranchUpdateDto
    {
        [Required(ErrorMessage = "Branch Name is required")]
        [StringLength(100, MinimumLength = 3)]
        public string BranchName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a location.")]
        [EnumDataType(typeof(BCLibraryLocation), ErrorMessage = "Please select a valid BC Library Location.")]
        public BCLibraryLocation Location { get; set; }
    }
}