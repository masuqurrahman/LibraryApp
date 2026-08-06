using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApp.Models
{
    public class LibraryBranch
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Name")]
        public string BranchName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select location.")]
        [Display(Name = "Location")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select location.")]
        public BCLibraryLocation Location { get; set; }
        
        public ICollection<Book>? Books { get; set; }

        // Enum for BC library locations
        public enum BCLibraryLocation
        {
            // Metro Vancouver Region
            [Display(Name = "Vancouver Public Library - Central Branch")]
            VancouverCentral = 1,

            [Display(Name = "Surrey City Centre Library")]
            SurreyCityCentre = 2,

            [Display(Name = "Burnaby Public Library - Metrotown Branch")]
            BurnabyMetrotown = 3,

            [Display(Name = "Richmond Public Library - Brighouse Branch")]
            RichmondBrighouse = 4,

            [Display(Name = "Coquitlam Public Library - City Centre Branch")]
            CoquitlamCityCentre = 5,

            [Display(Name = "New Westminster Public Library - Main Branch")]
            NewWestminsterMain = 6,

            [Display(Name = "North Vancouver City Library")]
            NorthVancouverCity = 7,

            [Display(Name = "Langley Township Library")]
            LangleyTownship = 8,

            [Display(Name = "Delta - George Mackie Library")]
            DeltaGeorgeMackie = 9,

            [Display(Name = "Abbotsford Community Library")]
            AbbotsfordCommunity = 10
        }

    }
}