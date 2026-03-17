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
        public IActionResult Index()
        {
            // Fetch all fines with related Member and Book through BookIssue
            var fines = _context.Fines
                .Include(f => f.Member)
                .Include(f => f.BookIssue)
                    .ThenInclude(bi => bi.Book)
                .ToList();

            return View(fines);
        }

        // GET: Fine/Create
        public IActionResult Create()
        {
            // Members dropdown
            ViewBag.Members = new SelectList(_context.Members, "Id", "FullName");

            // BookIssues with Book and Member
            var bookIssues = _context.BookIssues
                .Include(bi => bi.Book)
                .Include(bi => bi.Member)
                .ToList();

            // Prepare data for table display
            var issuesForView = bookIssues.Select(bi => new
            {
                bi.Id,
                BookTitle = bi.Book?.Title ?? "Unknown Book",
                MemberName = bi.Member?.FullName ?? "Unknown Member",
                IssueDate = bi.IssueDate.ToString("yyyy-MM-dd"),
                ReturnDate = bi.ReturnDate.ToString("yyyy-MM-dd"),
                ActualReturnDate = bi.ActualReturnDate?.ToString("yyyy-MM-dd") ?? "-",
                FineAmount = bi.ActualReturnDate.HasValue
                    ? Math.Max((bi.ActualReturnDate.Value - bi.ReturnDate).Days * 5, 0)
                    : Math.Max((DateTime.Today - bi.ReturnDate).Days * 5, 0)
            }).ToList();

            ViewBag.BookIssues = issuesForView;

            return View();
        }

        // POST: Fine/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int MemberId, int BookIssueId, bool Paid)
        {
            if (MemberId == 0 || BookIssueId == 0)
            {
                TempData["ErrorMessage"] = "Please select a Member and a Book Issue.";
                return RedirectToAction(nameof(Create));
            }
            // Check if a Fine already exists for this BookIssue
            bool fineExists = _context.Fines.Any(f => f.BookIssueId == BookIssueId);

            if (fineExists)
            {
                TempData["ErrorMessage"] = "A fine for this Book Issue has already been created!";
                return RedirectToAction(nameof(Create));
            }

            // Fetch BookIssue
            var bookIssue = _context.BookIssues
                .Include(bi => bi.Book)
                .FirstOrDefault(bi => bi.Id == BookIssueId);

            if (bookIssue == null)
            {
                TempData["ErrorMessage"] = "Selected Book Issue not found.";
                return RedirectToAction(nameof(Create));
            }

            // Calculate fine
            DateTime effectiveReturn = bookIssue.ActualReturnDate ?? DateTime.Today;
            int overdueDays = (effectiveReturn - bookIssue.ReturnDate).Days;
            decimal fineAmount = overdueDays > 0 ? overdueDays * 5 : 0;

            // Create Fine record
            var fine = new LibraryMgntSystem.Models.Fine
            {
                MemberId = MemberId,
                BookIssueId = BookIssueId,
                Amount = fineAmount,
                Paid = Paid
            };

            _context.Fines.Add(fine);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Fine created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Fine/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Fetch Fine with related Member and BookIssue
            var fine = _context.Fines
                .Include(f => f.Member)
                .Include(f => f.BookIssue)
                    .ThenInclude(bi => bi.Book)
                .FirstOrDefault(f => f.Id == id);

            if (fine == null)
            {
                return NotFound();
            }

            return View(fine);
        }

        // GET: Fine/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var fine = _context.Fines
                .Include(f => f.Member)
                .Include(f => f.BookIssue)
                    .ThenInclude(bi => bi.Book)
                .FirstOrDefault(f => f.Id == id);

            if (fine == null)
                return NotFound();

            // Members dropdown for possible reassignment
            ViewBag.Members = new SelectList(_context.Members, "Id", "FullName", fine.MemberId);

            return View(fine);
        }

        // POST: Fine/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, bool? Paid)
        {
            // Fetch existing fine
            var fine = _context.Fines.Find(id);
            if (fine == null)
            {
                TempData["ErrorMessage"] = "Fine not found!";
                return RedirectToAction(nameof(Index));
            }

            // Update only if checkbox is checked (Paid=true)
            if (Paid.HasValue && Paid.Value)
            {
                fine.Paid = true;
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Fine marked as Paid successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "No changes made. Mark the checkbox to update.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Fine/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var fine = _context.Fines
                .Include(f => f.Member)
                .Include(f => f.BookIssue)
                    .ThenInclude(bi => bi.Book)
                .FirstOrDefault(f => f.Id == id);

            if (fine == null)
                return NotFound();

            return View(fine);
        }

        // POST: Fine/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var fine = _context.Fines.Find(id);
            if (fine == null)
            {
                TempData["ErrorMessage"] = "Fine not found!";
                return RedirectToAction(nameof(Index));
            }

            _context.Fines.Remove(fine);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Fine deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

    }
}