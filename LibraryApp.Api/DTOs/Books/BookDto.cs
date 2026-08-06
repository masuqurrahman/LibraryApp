namespace LibraryApp.Api.Dtos.Books
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int AuthorId { get; set; }
        public int LibraryBranchId { get; set; }
        public DateTime PublishedDate { get; set; }
        public int Category { get; set; }
    }
}
