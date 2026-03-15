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

    public IActionResult Create()
    {
      ViewBag.Members = new SelectList(_context.Members, "Id", "FullName");
      ViewBag.BookIssues = new SelectList(_context.BookIssues.Include(bi => bi.Book), "Id", "Book.Title");
      return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Fine fine)
    {
      if (ModelState.IsValid)
      {
        _context.Add(fine);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
      }

      ViewBag.Members = new SelectList(_context.Members, "Id", "FullName", fine.MemberId);
      ViewBag.BookIssues = new SelectList(_context.BookIssues.Include(bi => bi.Book), "Id", "Book.Title", fine.BookIssueId);
      return View(fine);
    }
    // GET: Fine
    public async Task<IActionResult> Index()
    {
      var fines = await _context.Fines
          .Include(f => f.Member)
          .Include(f => f.BookIssue)
              .ThenInclude(bi => bi.Book)
          .ToListAsync();

      return View(fines);
    }

    // GET: Fine/AddFine/5
    public async Task<IActionResult> AddFine(int bookIssueId)
    {
      var issue = await _context.BookIssues
          .Include(bi => bi.Member)
          .FirstOrDefaultAsync(bi => bi.Id == bookIssueId);

      if (issue == null) return NotFound();

      decimal fineAmount = CalculateFine(DateTime.Now, issue.ReturnDate);

      if (fineAmount > 0)
      {
        var fine = new Fine
        {
          MemberId = issue.MemberId,
          BookIssueId = bookIssueId,
          Amount = fineAmount,
          Paid = false
        };

        _context.Fines.Add(fine);
        await _context.SaveChangesAsync();
      }

      return RedirectToAction("Index");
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

      return RedirectToAction("Index");
    }

    // Utility method to calculate fine
    private decimal CalculateFine(DateTime actualReturnDate, DateTime dueDate, decimal finePerDay = 5)
    {
      int overdueDays = (actualReturnDate - dueDate).Days;
      return overdueDays > 0 ? overdueDays * finePerDay : 0;
    }
  }
}