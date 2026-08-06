using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Api.Dtos.Requisitions; // Add DTO Namespace
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequisitionsApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RequisitionsApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Requisitions
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<RequisitionDto>>> GetRequisitions()
        {
            // Project to DTO to avoid recursion
            return await _context.Requisitions
                .AsNoTracking()
                .Select(r => new RequisitionDto
                {
                    Id = r.Id,
                    RequisitionDate = r.RequisitionDate,
                    IsReturned = r.IsReturned,
                    CustomerId = r.CustomerId,
                    // Use null coalescing in case relation is broken/missing
                    CustomerName = r.Customer != null ? r.Customer.Name : "Unknown",
                    BookId = r.BookId,
                    BookTitle = r.Book != null ? r.Book.Title : "Unknown"
                })
                .ToListAsync();
        }

        // GET: api/Requisitions/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<RequisitionDto>> GetRequisition(int id)
        {
            var requisitionDto = await _context.Requisitions
                .AsNoTracking()
                .Where(r => r.Id == id)
                .Select(r => new RequisitionDto
                {
                    Id = r.Id,
                    RequisitionDate = r.RequisitionDate,
                    IsReturned = r.IsReturned,
                    CustomerId = r.CustomerId,
                    CustomerName = r.Customer != null ? r.Customer.Name : "Unknown",
                    BookId = r.BookId,
                    BookTitle = r.Book != null ? r.Book.Title : "Unknown"
                })
                .FirstOrDefaultAsync();

            if (requisitionDto == null)
            {
                return NotFound();
            }

            return requisitionDto;
        }

        // POST: api/Requisitions
        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<RequisitionDto>> PostRequisition(RequisitionCreateDto requisitionDto)
        {
            // 1. Validate relationships exist
            if (!await _context.Books.AnyAsync(b => b.Id == requisitionDto.BookId))
            {
                return BadRequest("Invalid BookId: Book does not exist.");
            }
            if (!await _context.Customers.AnyAsync(c => c.Id == requisitionDto.CustomerId))
            {
                return BadRequest("Invalid CustomerId: Customer does not exist.");
            }

            // 2. Business Logic: Check if book is currently borrowed (and not returned)
            bool isBorrowed = await _context.Requisitions
                .AnyAsync(r => r.BookId == requisitionDto.BookId && !r.IsReturned);

            if (isBorrowed)
            {
                return Conflict(new { message = "This book is currently checked out by another customer." });
            }

            // 3. Create Entity
            var requisition = new Requisition
            {
                CustomerId = requisitionDto.CustomerId,
                BookId = requisitionDto.BookId,
                RequisitionDate = DateTime.Now,
                IsReturned = false
            };

            _context.Requisitions.Add(requisition);
            await _context.SaveChangesAsync();

            // 4. Return DTO (Need to fetch names for the response)
            // Efficient way: Fetch just the names needed for the response DTO
            var bookTitle = await _context.Books
                .Where(b => b.Id == requisitionDto.BookId)
                .Select(b => b.Title)
                .FirstOrDefaultAsync();

            var customerName = await _context.Customers
                .Where(c => c.Id == requisitionDto.CustomerId)
                .Select(c => c.Name)
                .FirstOrDefaultAsync();

            var responseDto = new RequisitionDto
            {
                Id = requisition.Id,
                RequisitionDate = requisition.RequisitionDate,
                IsReturned = requisition.IsReturned,
                CustomerId = requisition.CustomerId,
                CustomerName = customerName ?? "Unknown",
                BookId = requisition.BookId,
                BookTitle = bookTitle ?? "Unknown"
            };

            return CreatedAtAction(nameof(GetRequisition), new { id = requisition.Id }, responseDto);
        }

        // PUT: api/Requisitions/5
        [HttpPut("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> PutRequisition(int id, RequisitionUpdateDto requisitionDto)
        {
            var requisition = await _context.Requisitions.FindAsync(id);

            if (requisition == null)
            {
                return NotFound();
            }

            // Update only allowed fields (Return status)
            requisition.IsReturned = requisitionDto.IsReturned;

            _context.Entry(requisition).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RequisitionExists(id))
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

        // DELETE: api/Requisitions/5
        [HttpDelete("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> DeleteRequisition(int id)
        {
            var requisition = await _context.Requisitions.FindAsync(id);
            if (requisition == null)
            {
                return NotFound();
            }

            _context.Requisitions.Remove(requisition);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RequisitionExists(int id)
        {
            return _context.Requisitions.Any(e => e.Id == id);
        }
    }
}