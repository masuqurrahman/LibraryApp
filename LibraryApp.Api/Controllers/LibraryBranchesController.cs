using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Api.Dtos.LibraryBranches; // DTO Namespace
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryBranchesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LibraryBranchesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/LibraryBranches
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<LibraryBranchDto>>> GetLibraryBranches()
        {
            // Projecting Branch -> Books
            return await _context.LibraryBranches
                .AsNoTracking()
                .Select(lb => new LibraryBranchDto
                {
                    Id = lb.Id,
                    BranchName = lb.BranchName,
                    Location = lb.Location.ToString(), // Convert Enum to Text
                    Books = lb.Books!.Select(b => new BranchBookDto
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Price = b.Price,
                        Category = b.Category.ToString(),
                        // Safe navigation check for Author name
                        AuthorName = b.Author != null ? b.Author.Name : "Unknown"
                    }).ToList()
                })
                .ToListAsync();
        }

        // GET: api/LibraryBranches/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<LibraryBranchDto>> GetLibraryBranch(int id)
        {
            var libraryBranchDto = await _context.LibraryBranches
                .AsNoTracking()
                .Where(lb => lb.Id == id)
                .Select(lb => new LibraryBranchDto
                {
                    Id = lb.Id,
                    BranchName = lb.BranchName,
                    Location = lb.Location.ToString(),
                    Books = lb.Books!.Select(b => new BranchBookDto
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Price = b.Price,
                        Category = b.Category.ToString(),
                        AuthorName = b.Author != null ? b.Author.Name : "Unknown"
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (libraryBranchDto == null)
            {
                return NotFound();
            }

            return libraryBranchDto;
        }

        // POST: api/LibraryBranches
        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<LibraryBranchDto>> PostLibraryBranch(LibraryBranchCreateDto branchDto)
        {
            // Map DTO to Entity
            var libraryBranch = new LibraryBranch
            {
                BranchName = branchDto.BranchName.Trim(),
                Location = branchDto.Location
            };

            _context.LibraryBranches.Add(libraryBranch);
            await _context.SaveChangesAsync();

            // Return the DTO structure using the GET method logic
            return CreatedAtAction(nameof(GetLibraryBranch), new { id = libraryBranch.Id },
                new LibraryBranchDto
                {
                    Id = libraryBranch.Id,
                    BranchName = libraryBranch.BranchName,
                    Location = libraryBranch.Location.ToString()
                });
        }

        // PUT: api/LibraryBranches/5
        [HttpPut("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> PutLibraryBranch(int id, LibraryBranchUpdateDto branchDto)
        {
            var libraryBranch = await _context.LibraryBranches.FindAsync(id);

            if (libraryBranch == null)
            {
                return NotFound();
            }

            // Update fields
            libraryBranch.BranchName = branchDto.BranchName.Trim();
            libraryBranch.Location = branchDto.Location;

            // EF Core tracks the entity, so we just set state to Modified
            _context.Entry(libraryBranch).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LibraryBranchExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/LibraryBranches/5
        [HttpDelete("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> DeleteLibraryBranch(int id)
        {
            var libraryBranch = await _context.LibraryBranches.FindAsync(id);
            if (libraryBranch == null)
            {
                return NotFound();
            }

            // Optional: Check if branch has books before deleting? 
            // For now, we assume Cascade Delete or allow it.
            _context.LibraryBranches.Remove(libraryBranch);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LibraryBranchExists(int id)
        {
            return _context.LibraryBranches.Any(e => e.Id == id);
        }
    }
}