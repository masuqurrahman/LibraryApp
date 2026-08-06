using LibraryApp.Api.Dtos.Books;
using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static LibraryApp.Models.Book;

namespace LibraryApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BooksApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/BooksApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks()
        {
            var books = await _context.Books
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Price = (decimal)b.Price, 
                    AuthorId = b.AuthorId,
                    LibraryBranchId = b.LibraryBranchId,
                    PublishedDate = b.PublishedDate,
                    Category = (int)b.Category
                })
                .ToListAsync();

            return Ok(books);
        }

        // GET: api/BooksApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetBook(int id)
        {
            var book = await _context.Books
                .Where(b => b.Id == id)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Price = (decimal)b.Price,
                    AuthorId = b.AuthorId,
                    LibraryBranchId = b.LibraryBranchId,
                    PublishedDate = b.PublishedDate,
                    Category = (int)b.Category
                })
                .FirstOrDefaultAsync();

            if (book == null)
                return NotFound();

            return Ok(book);
        }

        // POST: api/BooksApi
        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<BookDto>> CreateBook(BookCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var book = new Book
            {
                Title = dto.Title,
                Price = (double)dto.Price, 
                AuthorId = dto.AuthorId,
                LibraryBranchId = dto.LibraryBranchId,
                PublishedDate = dto.PublishedDate,
                Category = (BookCategory)dto.Category
            };

            try
            {
                _context.Books.Add(book);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("FOREIGN KEY") == true)
            {
                return BadRequest("Invalid AuthorId or LibraryBranchId.");
            }

            var resultDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Price = (decimal)book.Price,
                AuthorId = book.AuthorId,
                LibraryBranchId = book.LibraryBranchId,
                PublishedDate = book.PublishedDate,
                Category = (int)book.Category
            };

            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, resultDto);
        }

        // PUT: api/BooksApi/5
        [HttpPut("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> UpdateBook(int id, UpdateBookDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            book.Title = dto.Title;
            book.Price = (double)dto.Price;
            book.AuthorId = dto.AuthorId;
            book.LibraryBranchId = dto.LibraryBranchId;
            book.PublishedDate = dto.PublishedDate;
            book.Category = (BookCategory)dto.Category;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("FOREIGN KEY") == true)
            {
                return BadRequest("Invalid AuthorId or LibraryBranchId.");
            }

            return NoContent();
        }

        // DELETE: api/BooksApi/5
        [HttpDelete("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            _context.Books.Remove(book);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("FOREIGN KEY") == true)
            {
                return BadRequest("Cannot delete this book because it is referenced by other records.");
            }

            return NoContent();
        }


    }
}
