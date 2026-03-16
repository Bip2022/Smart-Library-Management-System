using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryMgntSystem.Data;
using LibraryMgntSystem.Models;

namespace LibraryMgntSystem.Controllers
{
    public class BookIssueController : Controller
    {
        private readonly AppDbContext _context;

        public BookIssueController(AppDbContext context)
        {
            _context = context;
        }



        // LIST + SEARCH
        public async Task<IActionResult> Index(string searchString, DateTime? issueDate)
        {
            var issues = _context.BookIssues
                .Include(b => b.Book)
                .Include(m => m.Member)
                .AsQueryable();

            // Search by Book Title or Member Name
            if (!string.IsNullOrEmpty(searchString))
            {
                string lowerSearch = searchString.ToLower();

                issues = issues.Where(ib =>
                    (ib.Book != null && ib.Book.Title.ToLower().Contains(lowerSearch)) ||
                    (ib.Member != null && ib.Member.FullName.ToLower().Contains(lowerSearch))
                );
            }

            // Filter by Issue Date
            if (issueDate.HasValue)
            {
                issues = issues.Where(i => i.IssueDate.Date == issueDate.Value.Date);
            }

            ViewBag.SearchString = searchString;
            ViewBag.IssueDate = issueDate;

            return View(await issues.ToListAsync());
        }

        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.Books = new SelectList(_context.Books, "Id", "Title");
            ViewBag.Members = new SelectList(_context.Members, "Id", "FullName");
            return View();
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookIssue issue)
        {
            if (ModelState.IsValid)
            {
                // Check if the same book is already issued to the same member and not returned yet
                bool exists = await _context.BookIssues.AnyAsync(bi =>
                    bi.BookId == issue.BookId &&
                    bi.MemberId == issue.MemberId &&
                    !bi.IsReturned
                );

                if (exists)
                {
                    TempData["ErrorMessage"] = "This book is already issued to this member and not returned yet.";
                }
                else
                {
                    _context.BookIssues.Add(issue);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Book issued successfully!";
                    return RedirectToAction(nameof(Index));
                }
            }

            // Re-populate dropdowns if validation fails
            ViewBag.Books = new SelectList(_context.Books, "Id", "Title", issue.BookId);
            ViewBag.Members = new SelectList(_context.Members, "Id", "FullName", issue.MemberId);

            return View(issue);
        }

        // DETAILS
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var issue = await _context.BookIssues
                .Include(b => b.Book)
                .Include(m => m.Member)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (issue == null) return NotFound();

            return View(issue);
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var issue = await _context.BookIssues.FindAsync(id);
            if (issue == null) return NotFound();

            ViewBag.Books = new SelectList(_context.Books, "Id", "Title", issue.BookId);
            ViewBag.Members = new SelectList(_context.Members, "Id", "FullName", issue.MemberId);

            return View(issue);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BookIssue issue)
        {
            if (id != issue.Id) return NotFound();

            // Fetch the existing record
            var existingIssue = await _context.BookIssues.FirstOrDefaultAsync(b => b.Id == id);
            if (existingIssue == null) return NotFound();


            if (!ModelState.IsValid)
            {
                ViewBag.Books = new SelectList(_context.Books, "Id", "Title", issue.BookId);
                ViewBag.Members = new SelectList(_context.Members, "Id", "FullName", issue.MemberId);
                return View(issue);
            }
            // नयाँ values calculate गर्ने
            DateTime? newActualReturnDate = issue.IsReturned
                ? issue.ActualReturnDate ?? DateTime.Now
                : null;

            bool newIsReturned = issue.IsReturned;

            // Check if any editable fields changed
            bool isChanged = existingIssue.ActualReturnDate != issue.ActualReturnDate
                           || existingIssue.IsReturned != issue.ActualReturnDate.HasValue;

            if (!isChanged)
            {
                TempData["ErrorMessage"] = "No changes were made.";
                return RedirectToAction(nameof(Index));
            }

            // Update only the editable fields

            existingIssue.ActualReturnDate = issue.ActualReturnDate;
            existingIssue.IsReturned = issue.ActualReturnDate.HasValue;

            try
            {
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Book issue updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookIssueExists(issue.Id)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }
        private bool BookIssueExists(int id)
        {
            return _context.BookIssues.Any(e => e.Id == id);
        }







        // DELETE GET
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var issue = await _context.BookIssues
                .Include(b => b.Book)
                .Include(m => m.Member)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (issue == null) return NotFound();

            return View(issue);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var issue = await _context.BookIssues.FindAsync(id);

            if (issue == null)
                return NotFound();

            if (!issue.IsReturned)
            {
                TempData["ErrorMessage"] = "Cannot delete a book issue that is not returned.";
                return RedirectToAction(nameof(Index));
            }

            _context.BookIssues.Remove(issue);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Book issue deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}