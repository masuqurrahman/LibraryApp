using System;
using System.Collections.Generic;
using static LibraryApp.Models.Author;
using static LibraryApp.Models.Book; 

namespace LibraryApp.Api.Dtos.Authors
{
    // The Main Response Object
    public class AuthorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Biography { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? DateOfDeath { get; set; }
        public string Nationality { get; set; } = string.Empty; // Returning string is often nicer for APIs than int 

        // This list will contain our "Simplified" books
        public ICollection<AuthorBookDto> Books { get; set; } = new List<AuthorBookDto>();
    }

    // A Simplified Book Object (No Branch Info!)
    public class AuthorBookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public double Price { get; set; }
        public string Category { get; set; } = string.Empty;
        public DateTime PublishedDate { get; set; }
    }
}