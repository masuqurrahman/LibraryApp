using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Api.Dtos.Authors;


namespace LibraryApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthorsApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Authors
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAuthors()
        {
            // Projection: We select ONLY the fields we defined in our DTO
            var authors = await _context.Authors
                .Select(a => new AuthorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Biography = a.Biography,
                    DateOfBirth = a.DateOfBirth,
                    DateOfDeath = a.DateOfDeath,
                    // Convert Enum to String for better readability (Optional)
                    Nationality = a.Nationality.ToString() ?? "Unknown",

                    // Map the Books collection, but strictly to our "Safe" DTO
                    Books = a.Books!.Select(b => new AuthorBookDto
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Price = b.Price,
                        Category = b.Category.ToString(),
                        PublishedDate = b.PublishedDate
                        // Note: We deliberately do NOT map LibraryBranch here
                    }).ToList()
                })
                .ToListAsync();

            return authors;
        }

        // GET: api/Authors/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthorDto>> GetAuthor(int id)
        {
            var authorDto = await _context.Authors
                .Where(a => a.Id == id)
                .Select(a => new AuthorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Biography = a.Biography,
                    DateOfBirth = a.DateOfBirth,
                    DateOfDeath = a.DateOfDeath,
                    Nationality = a.Nationality.ToString() ?? "Unknown",
                    Books = a.Books!.Select(b => new AuthorBookDto
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Price = b.Price,
                        Category = b.Category.ToString(),
                        PublishedDate = b.PublishedDate
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (authorDto == null)
            {
                return NotFound();
            }

            return authorDto;
        }        
        // ----------------------------------------------------------------------
        // POST: api/AuthorsApi
        // Protected — Requires Bearer Token
        // ----------------------------------------------------------------------
        // POST: api/Authors
        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<Author>> PostAuthor(AuthorCreateDto authorDto)
        {
            // Map DTO to Model
            var author = new Author
            {
                Name = authorDto.Name,
                Biography = authorDto.Biography,
                DateOfBirth = authorDto.DateOfBirth,
                DateOfDeath = authorDto.DateOfDeath,
                Nationality = authorDto.Nationality,
                CreatedAt = DateTime.UtcNow // Set server-side
            };

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, author);
        }

        // ----------------------------------------------------------------------
        // PUT: api/AuthorsApi/5
        // Protected — Requires Bearer Token
        // ----------------------------------------------------------------------
        // PUT: api/Authors/5
        [HttpPut("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> PutAuthor(int id, AuthorUpdateDto authorDto)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null)
            {
                return NotFound();
            }

            // Map DTO to existing Model
            author.Name = authorDto.Name;
            author.Biography = authorDto.Biography;
            author.DateOfBirth = authorDto.DateOfBirth;
            author.DateOfDeath = authorDto.DateOfDeath;
            author.Nationality = authorDto.Nationality;

            // Update timestamp
            author.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AuthorExists(id)) return NotFound();
                throw;
            }

            return NoContent();
        }
        // ----------------------------------------------------------------------
        // DELETE: api/AuthorsApi/5
        // Protected — Requires Bearer Token
        // ----------------------------------------------------------------------
        [HttpDelete("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author == null)
                return NotFound();

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ----------------------------------------------------------------------
        private bool AuthorExists(int id)
        {
            return _context.Authors.Any(e => e.Id == id);
        }
    }
}
