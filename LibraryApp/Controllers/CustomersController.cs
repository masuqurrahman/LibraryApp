using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApp.Controllers
{
    public class CustomersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

 
        public CustomersController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Customers
        public async Task<IActionResult> Index()
        {
            return View(await _context.Customers.ToListAsync());
        }

        // GET: Customers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        /*
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Email,Phone")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }
        */

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Email,Phone")] Customer customer)
        {
            if (!ModelState.IsValid)
                return View(customer);

            // Trim email for consistency
            var email = customer.Email.Trim();

            // 1. Check if email already exists in Customers table
            var customerExists = await _context.Customers.AnyAsync(c => c.Email == email);
            if (customerExists)
            {
                ModelState.AddModelError("Email", "This email is already registered as a customer.");
                return View(customer);
            }

            // 2. Check if email already exists in Identity users
            var identityUserExists = await _userManager.FindByEmailAsync(email);
            if (identityUserExists != null)
            {
                ModelState.AddModelError("Email", "This email is already registered as a user.");
                return View(customer);
            }

            // 3. Save the new customer
            customer.Email = email;
            customer.Name = customer.Name.Trim();
            customer.Phone = customer.Phone?.Trim() ?? string.Empty;

            _context.Add(customer);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        /*
        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }
        */

        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound();

            // Check if email/name are linked to an Identity user
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.CustomerId == customer.Id);

            ViewBag.EmailLocked = (user != null);
            ViewBag.NameLocked = (user != null);

            return View(customer);
        }


        // POST: Customers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        /*
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,Phone")] Customer customer)
        {
            if (id != customer.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }
        */
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,Phone")] Customer customer, string? newPassword)
        {
            if (id != customer.Id)
            {
                return NotFound();
            }

            // 1. Fetch the linked user (if any)
            // We check this BEFORE ModelState to ensure ViewBag is populated correctly if we return the View.
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.CustomerId == customer.Id);

            // 2. Set ViewBag variables for the View to lock/unlock fields
            bool isLinkedUser = (user != null);
            ViewBag.EmailLocked = isLinkedUser;
            ViewBag.NameLocked = isLinkedUser;

            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            // 3. Safe Trimming (Use ?. to prevent NullReference warnings/crashes)
            customer.Name = customer.Name?.Trim() ?? string.Empty;
            customer.Phone = customer.Phone?.Trim() ?? string.Empty;

            // 4. Handle Logic
            // FIX: Check (user != null) explicitly so the compiler knows 'user' is safe to use below.
            if (user != null)
            {
                // --- Linked User Logic ---

                // Security: Force the customer email to match the User account email
                customer.Email = user.Email ?? string.Empty;

                // Handle Password Change
                if (!string.IsNullOrEmpty(newPassword))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

                    if (!result.Succeeded)
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError("newPassword", error.Description);
                        }
                        // Return view with errors (ViewBag is already set above)
                        return View(customer);
                    }
                }
            }
            else
            {
                // --- Non-Linked Customer Logic ---

                // Check for duplicate emails in Customers table
                var emailExists = await _context.Customers
                    .AnyAsync(c => c.Email == customer.Email && c.Id != customer.Id);

                if (emailExists)
                {
                    ModelState.AddModelError("Email", "This email is already registered.");
                    return View(customer);
                }

                // Prevent setting password for non-linked customers
                if (!string.IsNullOrEmpty(newPassword))
                {
                    ModelState.AddModelError("newPassword", "Cannot set password. No login account exists for this customer yet.");
                    return View(customer);
                }
            }

            try
            {
                _context.Update(customer);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomerExists(customer.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }
        /*
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,Phone")] Customer customer)
        {
            if (id != customer.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(customer);

            // Trim values
            customer.Name = customer.Name.Trim();
            customer.Phone = customer.Phone?.Trim() ?? string.Empty;

            // Check if email is linked to Identity user
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.CustomerId == customer.Id);
            if (user != null)
            {
                // Email is linked cannot be edited
                customer.Email = user.Email;
            }
            else
            {
                // Email is editable check for duplicates
                var emailExists = await _context.Customers
                    .AnyAsync(c => c.Email == customer.Email && c.Id != customer.Id);
                if (emailExists)
                {
                    ModelState.AddModelError("Email", "This email is already registered.");
                    return View(customer);
                }
            }

            try
            {
                _context.Update(customer);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomerExists(customer.Id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }
        */

        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Find the customer
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            // Find the linked ApplicationUser (if exists)
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.CustomerId == id);
            if (user != null)
            {
                // Remove external logins first (to avoid FK issues)
                var logins = await _userManager.GetLoginsAsync(user);
                foreach (var login in logins)
                {
                    await _userManager.RemoveLoginAsync(user, login.LoginProvider, login.ProviderKey);
                }

                // Delete user from Identity
                await _userManager.DeleteAsync(user);
            }

            // Remove the customer record
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.Id == id);
        }
    }
}
