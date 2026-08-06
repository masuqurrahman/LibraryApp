using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Api.Dtos.Customers; // Import the DTOs
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersApiController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomersApiController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: api/customers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetCustomers()
        {
            // PROJECTION: Map DB Entity to DTO to show Requisitions -> Book
            var customers = await _context.Customers
                .AsNoTracking()
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    Phone = c.Phone,
                    Requisitions = c.Requisitions.Select(r => new CustomerRequisitionDto
                    {
                        Id = r.Id,
                        RequisitionDate = r.RequisitionDate,
                        IsReturned = r.IsReturned,
                        // Map Book details, but EXCLUDE Branch info
                        Book = r.Book == null ? null : new CustomerBookDto
                        {
                            Id = r.Book.Id,
                            Title = r.Book.Title,
                            Price = r.Book.Price,
                            Category = r.Book.Category.ToString()
                        }
                    }).ToList()
                })
                .ToListAsync();

            return customers;
        }

        // GET: api/customers/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CustomerDto>> GetCustomer(int id)
        {
            var customerDto = await _context.Customers
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    Phone = c.Phone,
                    Requisitions = c.Requisitions.Select(r => new CustomerRequisitionDto
                    {
                        Id = r.Id,
                        RequisitionDate = r.RequisitionDate,
                        IsReturned = r.IsReturned,
                        Book = r.Book == null ? null : new CustomerBookDto
                        {
                            Id = r.Book.Id,
                            Title = r.Book.Title,
                            Price = r.Book.Price,
                            Category = r.Book.Category.ToString()
                        }
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (customerDto == null)
                return NotFound();

            return customerDto;
        }

        // POST: api/customers
        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<ActionResult<CustomerDto>> PostCustomer(CustomerCreateDto customerDto)
        {
            // 1. Safe normalization
            var email = customerDto.Email.Trim();
            var name = customerDto.Name.Trim();
            var phone = customerDto.Phone?.Trim() ?? string.Empty;

            // 2. Validation
            if (await _context.Customers.AnyAsync(c => c.Email == email))
                return Conflict(new { message = "This email is already registered as a customer." });

            if (await _userManager.FindByEmailAsync(email) != null)
                return Conflict(new { message = "This email is already registered as a user." });

            // 3. Create Customer Record
            var customer = new Customer
            {
                Name = name,
                Email = email,
                Phone = phone
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            // 4. (New) Create Identity User if Password is provided
            if (!string.IsNullOrEmpty(customerDto.Password))
            {
                var user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    CustomerId = customer.Id // Link them immediately
                };

                var result = await _userManager.CreateAsync(user, customerDto.Password);

                if (!result.Succeeded)
                {
                    // Rollback: If user creation fails, delete the customer we just made
                    _context.Customers.Remove(customer);
                    await _context.SaveChangesAsync();
                    return BadRequest(new { message = "User creation failed", errors = result.Errors });
                }
            }

            return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id },
                new CustomerDto { Id = customer.Id, Name = name, Email = email, Phone = phone });
        }

        // PUT: api/customers/5
        [HttpPut("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> PutCustomer(int id, CustomerUpdateDto customerDto)
        {
            var existingCustomer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
            if (existingCustomer == null) return NotFound();

            var newEmail = customerDto.Email.Trim();
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.CustomerId == id);

            // 1. Handle Email Update Logic
            if (user != null)
            {
                // Linked user: Email is locked to User account
                existingCustomer.Email = user.Email ?? existingCustomer.Email;
            }
            else
            {
                // Not linked: Check for duplicates
                if (!string.Equals(newEmail, existingCustomer.Email, StringComparison.OrdinalIgnoreCase))
                {
                    if (await _context.Customers.AnyAsync(c => c.Email == newEmail && c.Id != id))
                        return Conflict(new { message = "This email is already taken." });

                    existingCustomer.Email = newEmail;
                }
            }

            // 2. Update Standard Fields
            existingCustomer.Name = customerDto.Name.Trim();
            existingCustomer.Phone = customerDto.Phone?.Trim() ?? string.Empty;

            // 3. (New) Handle Password Reset
            if (!string.IsNullOrEmpty(customerDto.NewPassword))
            {
                // --- NEW MANUAL CHECK ---
                if (customerDto.NewPassword.Length < 6)
                {
                    return BadRequest(new { message = "Password must be at least 6 characters long." });
                }
                // ------------------------

                if (user == null)
                {
                    return BadRequest(new { message = "Cannot set password. No login account exists for this customer." });
                }

                // Admin Reset Password Logic
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, token, customerDto.NewPassword);

                if (!result.Succeeded)
                {
                    return BadRequest(new { message = "Password reset failed", errors = result.Errors });
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomerExists(id)) return NotFound();
                throw;
            }

            return NoContent();
        }
        // DELETE: api/customers/5
        [HttpDelete("{id:int}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            // Cascade delete Identity User logic
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.CustomerId == id);
            if (user != null)
            {
                var logins = await _userManager.GetLoginsAsync(user);
                foreach (var login in logins)
                    await _userManager.RemoveLoginAsync(user, login.LoginProvider, login.ProviderKey);

                await _userManager.DeleteAsync(user);
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(x => x.Id == id);
        }
    }
}