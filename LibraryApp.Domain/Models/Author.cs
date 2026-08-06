using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static LibraryApp.Models.Book;

namespace LibraryApp.Models
{
    public class Author
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Name")] 
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Biography")]
        public string? Biography { get; set; }

        [Required]
        [Display(Name = "Date of Birth")]
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Date of Death")]
        [DisplayFormat(DataFormatString = "{0:MMMM dd, yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? DateOfDeath { get; set; }

        [Required(ErrorMessage = "Please select nationality.")]
        [Display(Name = "Nationality")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Nationality.")]
        public AuthorNationality? Nationality { get; set; }

        [Display(Name = "Created At")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}", ApplyFormatInEditMode = true)]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Last Updated")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd HH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public ICollection<Book>? Books { get; set; }

        public enum AuthorNationality
        {
            // North America
            [Display(Name = "American")]
            American = 1,

            [Display(Name = "Canadian")]
            Canadian = 2,

            [Display(Name = "Mexican")]
            Mexican = 3,

            // South America
            [Display(Name = "Brazilian")]
            Brazilian = 4,

            [Display(Name = "Argentinian")]
            Argentinian = 5,

            [Display(Name = "Chilean")]
            Chilean = 6,

            // Europe
            [Display(Name = "British")]
            British = 7,

            [Display(Name = "French")]
            French = 8,

            [Display(Name = "German")]
            German = 9,

            [Display(Name = "Italian")]
            Italian = 10,

            [Display(Name = "Spanish")]
            Spanish = 11,

            [Display(Name = "Dutch")]
            Dutch = 12,

            [Display(Name = "Swiss")]
            Swiss = 13,

            [Display(Name = "Swedish")]
            Swedish = 14,

            [Display(Name = "Russian")]
            Russian = 15,

            [Display(Name = "Polish")]
            Polish = 16,

            // Asia
            [Display(Name = "Chinese")]
            Chinese = 17,

            [Display(Name = "Japanese")]
            Japanese = 18,

            [Display(Name = "Indian")]
            Indian = 19,

            [Display(Name = "Pakistani")]
            Pakistani = 20,

            [Display(Name = "Bangladeshi")]
            Bangladeshi = 21,

            [Display(Name = "Indonesian")]
            Indonesian = 22,

            [Display(Name = "Filipino")]
            Filipino = 23,

            [Display(Name = "South Korean")]
            SouthKorean = 24,

            [Display(Name = "Saudi Arabian")]
            SaudiArabian = 25,

            [Display(Name = "Turkish")]
            Turkish = 26,

            [Display(Name = "Vietnamese")]
            Vietnamese = 27,

            [Display(Name = "Thai")]
            Thai = 28,

            [Display(Name = "Malaysian")]
            Malaysian = 29,

            [Display(Name = "Singaporean")]
            Singaporean = 30,

            // Africa
            [Display(Name = "Egyptian")]
            Egyptian = 31,

            [Display(Name = "Nigerian")]
            Nigerian = 32,

            [Display(Name = "South African")]
            SouthAfrican = 33,

            [Display(Name = "Kenyan")]
            Kenyan = 34,

            [Display(Name = "Ethiopian")]
            Ethiopian = 35,

            [Display(Name = "Moroccan")]
            Moroccan = 36,

            // Oceania
            [Display(Name = "Australian")]
            Australian = 37,

            [Display(Name = "New Zealander")]
            NewZealander = 38,

            // Middle East
            [Display(Name = "Iranian")]
            Iranian = 39,

            [Display(Name = "Iraqi")]
            Iraqi = 40,

            [Display(Name = "Emirati")]
            Emirati = 41,

            [Display(Name = "Israeli")]
            Israeli = 42,

            // Others
            [Display(Name = "Other")]
            Other = 99
        }

    }
}