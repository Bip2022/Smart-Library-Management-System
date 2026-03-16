using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryMgntSystem.Models;
using LibraryMgntSystem.Data;

namespace LibraryMgntSystem.Controllers
{
    public class FineController : Controller
    {
        private readonly AppDbContext _context;

        public FineController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Fine
        public async Task<IActionResult> Index()
        {
            var fines = await _context.Fines
                .Include(f => f.Member)
                .Include(f => f.BookIssue)
                    .ThenInclude(bi => bi.Book)
                .ToListAsync();

            // Automatically calculate fine based on overdue days
            foreach (var fine in fines)
            {
                fine.Amount = fine.CalculatedFine;
            }

            return View(fines);
        }

        // GET: Fine/Create
        public IActionResult Create()
        {
            ViewBag.Members = new SelectList(_context.Members, "Id", "FullName");
            ViewBag.BookIssues = new SelectList(_context.BookIssues.Include(bi => bi.Book), "Id", "Book.Title");
            return View();
        }

        // POST: Fine/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Fine fine)
        {
            if (ModelState.IsValid)
            {
                // Automatically calculate fine based on selected BookIssue
                var issue = await _context.BookIssues
                    .Include(bi => bi.Book)
                    .FirstOrDefaultAsync(bi => bi.Id == fine.BookIssueId);

                if (issue != null)
                {
                    fine.Amount = (DateTime.Now - issue.ReturnDate).Days > 0 
                        ? (DateTime.Now - issue.ReturnDate).Days * 5 
                        : 0;
                }

                _context.Fines.Add(fine);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Members = new SelectList(_context.Members, "Id", "FullName", fine.MemberId);
            ViewBag.BookIssues = new SelectList(_context.BookIssues.Include(bi => bi.Book), "Id", "Book.Title", fine.BookIssueId);
            return View(fine);
        }

        // POST: Fine/MarkPaid/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkPaid(int id)
        {
            var fine = await _context.Fines.FindAsync(id);
            if (fine == null) return NotFound();

            fine.Paid = true;
            _context.Update(fine);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Optional: Utility to calculate fine
        private decimal CalculateFine(DateTime actualReturnDate, DateTime dueDate, decimal finePerDay = 5)
        {
            int overdueDays = (actualReturnDate - dueDate).Days;
            return overdueDays > 0 ? overdueDays * finePerDay : 0;
        }
    }
}