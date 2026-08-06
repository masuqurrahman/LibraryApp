using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LibraryApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            AppDbContext context,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _context = context;
            _configuration = configuration;
        }

        // ----------------------------------------------------------------------
        //  POST: api/Auth/Register
        // ----------------------------------------------------------------------
        // ----------------------------------------------------------------------
        //  POST: api/Auth/Register
        // ----------------------------------------------------------------------
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 0. Safe Normalization
            var email = model.Email.Trim();
            var name = model.Name.Trim();
            var phone = model.Phone?.Trim() ?? string.Empty;

            // 1. Validation: Check Customers table (Critical consistency check)
            if (await _context.Customers.AnyAsync(c => c.Email == email))
            {
                return Conflict(new { message = "This email is already registered as a customer." });
            }

            // 2. Validation: Check Identity Users
            if (await _userManager.FindByEmailAsync(email) != null)
            {
                return Conflict(new { message = "This email is already registered as a user." });
            }

            // 3. Create Customer entry FIRST
            var customer = new Customer
            {
                Name = name,
                Email = email,
                Phone = phone
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            // 4. Create Identity user linked to the new Customer
            var appUser = new ApplicationUser
            {
                UserName = email,
                Email = email,
                CustomerId = customer.Id // Link immediately
            };

            var result = await _userManager.CreateAsync(appUser, model.Password);

            if (!result.Succeeded)
            {
                // 5. ROLLBACK: If user creation fails, delete the customer we just made
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();

                // Return specific Identity errors (e.g., "Password too short")
                return BadRequest(new { message = "User creation failed", errors = result.Errors });
            }

            return Ok(new { message = "Registration successful." });
        }

        // ----------------------------------------------------------------------
        //  POST: api/Auth/Login
        // ----------------------------------------------------------------------
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
                return Unauthorized("Invalid email or password.");

            // Generate JWT
            var token = GenerateJwtToken(user);

            return Ok(token);
        }

        // ----------------------------------------------------------------------
        //  TOKEN GENERATION (5-minute expiry)
        // ----------------------------------------------------------------------
        private TokenResponse GenerateJwtToken(ApplicationUser user)
        {
            var jwtKey = _configuration["Jwt:Key"]!;
            var jwtIssuer = _configuration["Jwt:Issuer"]!;

            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            if (user.CustomerId.HasValue)
            {
                authClaims.Add(new Claim("CustomerId", user.CustomerId.Value.ToString()));
            }

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

            var expires = DateTime.UtcNow.AddMinutes(5); // <-- EXACT token lifetime

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: null,
                expires: expires,
                claims: authClaims,
                signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256)
            );

            return new TokenResponse
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAtUtc = expires
            };
        }
    }

    // ----------------------------------------------------------------------
    // DTOs
    // ----------------------------------------------------------------------
    public class RegisterDto
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public string? Phone { get; set; }
    }

    public class LoginDto
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }

    // ----------------------------------------------------------------------
    // TOKEN RESPONSE (returned to client)
    // ----------------------------------------------------------------------
    public class TokenResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
    }
}
