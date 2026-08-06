using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Controllers
{
    public class RequisitionsController : Controller
    {
        private readonly AppDbContext _context;

        public RequisitionsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Requisitions
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Requisitions.Include(r => r.Book).Include(r => r.Customer);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Requisitions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requisition = await _context.Requisitions
                .Include(r => r.Book)
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (requisition == null)
            {
                return NotFound();
            }

            return View(requisition);
        }

        // GET: Requisitions/Create
        public IActionResult Create()
        {
            // Get IDs of books currently checked out (not returned)
            var borrowedBookIds = _context.Requisitions
                .Where(r => !r.IsReturned)
                .Select(r => r.BookId)
                .ToList();

            // Only show books that are NOT borrowed
            var availableBooks = _context.Books
                .Where(b => !borrowedBookIds.Contains(b.Id))
                .ToList();

            ViewData["BookId"] = new SelectList(availableBooks, "Id", "Title");
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Name");
            return View();
        }

        // POST: Requisitions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CustomerId,BookId,RequisitionDate,IsReturned")] Requisition requisition)
        {
            if (ModelState.IsValid)
            {
                requisition.RequisitionDate = DateTime.Now; // enforce server-side
                _context.Add(requisition);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BookId"] = new SelectList(_context.Books, "Id", "Title", requisition.BookId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Name", requisition.CustomerId);
            return View(requisition);
        }

        // GET: Requisitions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requisition = await _context.Requisitions.FindAsync(id);
            if (requisition == null)
            {
                return NotFound();
            }

            //Get IDs of books currently borrowed by others (not returned)
            var borrowedBookIds = _context.Requisitions
                .Where(r => !r.IsReturned && r.Id != requisition.Id) // exclude current record
                .Select(r => r.BookId)
                .ToList();

            //Books available + the one currently assigned to this requisition
            var availableBooks = _context.Books
                .Where(b => !borrowedBookIds.Contains(b.Id) || b.Id == requisition.BookId)
                .ToList();

            ViewData["BookId"] = new SelectList(availableBooks, "Id", "Title", requisition.BookId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Name", requisition.CustomerId);

            return View(requisition);
        }

        // POST: Requisitions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CustomerId,BookId,RequisitionDate,IsReturned")] Requisition requisition)
        {
            if (id != requisition.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(requisition);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RequisitionExists(requisition.Id))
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
            ViewData["BookId"] = new SelectList(_context.Books, "Id", "Title", requisition.BookId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "Name", requisition.CustomerId);
            return View(requisition);
        }

        // GET: Requisitions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requisition = await _context.Requisitions
                .Include(r => r.Book)
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (requisition == null)
            {
                return NotFound();
            }

            return View(requisition);
        }

        // POST: Requisitions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var requisition = await _context.Requisitions.FindAsync(id);
            if (requisition != null)
            {
                _context.Requisitions.Remove(requisition);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RequisitionExists(int id)
        {
            return _context.Requisitions.Any(e => e.Id == id);
        }
    }
}
