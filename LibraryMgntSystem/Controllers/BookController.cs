using Microsoft.AspNetCore.Mvc;
using LibraryMgntSystem.Data;
using LibraryMgntSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryMgntSystem.Controllers
{
  public class BookController : Controller
  {
    public readonly AppDbContext _context;
    public BookController(AppDbContext context)
    {
      _context = context;
    }

    //GET:BOOK 
    public async Task<IActionResult> Index(string searchString)
    {
      var books = _context.Books.Include(b => b.Category).AsQueryable();

      if (!string.IsNullOrEmpty(searchString))
      {
        string lowerSearch = searchString.ToLower();
        books = books.Where(b =>
            b.Title.ToLower().Contains(lowerSearch) ||
            b.Author.ToLower().Contains(lowerSearch) ||
            b.Category.Name.ToLower().Contains(lowerSearch)
        );
      }

      ViewBag.SearchString = searchString; // send to view
      return View(await books.ToListAsync());
    }
    //GET:BOOK/CREATE
    public IActionResult Create()
    {
      ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name");
      return View();
    }
    //POST:BOOK/CREAATE
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
      if (!ModelState.IsValid)
      {
        ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
        return View(book);
      }

      try
      {
        // Check if book already exists (same title, author, category)
        var existingBook = await _context.Books
            .FirstOrDefaultAsync(b => b.Title == book.Title
                                   && b.Author == book.Author
                                   && b.CategoryId == book.CategoryId);

        if (existingBook != null)
        {
          // Book exists → increase copies
          existingBook.Copies += book.Copies;
          existingBook.Available = true; // if previously unavailable
          await _context.SaveChangesAsync();

          TempData["SuccessMessage"] = "Existing book updated with new copies!";
        }
        else
        {
          // Book does not exist → create new
          _context.Books.Add(book);
          await _context.SaveChangesAsync();

          TempData["SuccessMessage"] = "Book created successfully!";
        }

        return RedirectToAction(nameof(Index));
      }
      catch (DbUpdateException)
      {
        TempData["ErrorMessage"] = "Unable to save book. Try again.";
      }

      ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
      return View(book);
    }

    //GET:BOOK/EDIT
    public async Task<IActionResult> Edit(int? id)
    {
      if (id == null) return NotFound();

      var book = await _context.Books.FindAsync(id);
      if (book == null) return NotFound();

      ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
      return View(book);
    }

    //POST:BOOK/EDIT
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
      if (id != book.Id)
        return NotFound();

      if (!ModelState.IsValid)
      {
        ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
        return View(book);
      }

      try
      {
        var existingBook = await _context.Books.FindAsync(id);
        if (existingBook == null)
          return NotFound();

        // Check if anything changed
        bool isChanged =
            existingBook.Title != book.Title ||
            existingBook.Author != book.Author ||
            existingBook.CategoryId != book.CategoryId ||
            existingBook.Copies != book.Copies ||
            existingBook.Description != book.Description ||
            existingBook.Available != book.Available;

        if (isChanged)
        {
          // Update only changed values
          existingBook.Title = book.Title;
          existingBook.Author = book.Author;
          existingBook.CategoryId = book.CategoryId;
          existingBook.Copies = book.Copies;
          existingBook.Description = book.Description;
          existingBook.Available = book.Available;

          await _context.SaveChangesAsync();
          TempData["SuccessMessage"] = "Book updated successfully!";
        }
        else
        {
          TempData["InfoMessage"] = "No changes detected.";
        }

        return RedirectToAction(nameof(Index));
      }
      catch (DbUpdateException)
      {
        ModelState.AddModelError("", "Unable to save changes. Try again.");
      }

      ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
      return View(book);
    }

    //GET:BOOK/DETAILS
    public async Task<IActionResult> Details(int? id)
    {
      if (id == null) return NotFound();
      var book = await _context.Books.Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == id);

      if (book == null) return NotFound();
      return View(book);
    }
    //GET:BOOK/DELETE
    public async Task<IActionResult> Delete(int? id)
    {
      if (id == null) return NotFound();
      var book = await _context.Books.Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == id);

      if (book == null) return NotFound();
      return View(book);
    }
    //POST:BOOK/DELETE
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {

      var book = await _context.Books.FindAsync(id);
      if (book == null) return NotFound();

      // 🔴 Check BookIssues
      var hasIssues = _context.BookIssues.Any(bi => bi.BookId == id);

      if (hasIssues)
      {
        TempData["ErrorMessage"] = "Cannot delete book. This book has issue history!";
        return RedirectToAction(nameof(Index));
      }

      // 🔴 Check Reservations पनि
      var hasReservations = _context.BookReservations.Any(br => br.BookId == id);

      if (hasReservations)
      {
        TempData["ErrorMessage"] = "Cannot delete book. This book has reservations!";
        return RedirectToAction(nameof(Index));
      }

      // 🔴 Check Fines
      var hasFines = _context.Fines.Any(br => br.BookIssueId == id);


      if (hasFines)
      {
        TempData["ErrorMessage"] = "Cannot delete book. Fines are associated with this book!";
        return RedirectToAction(nameof(Index));
      }

      _context.Books.Remove(book);
      await _context.SaveChangesAsync();
      TempData["SuccessMessage"] = "Book deleted successfully!";
      return RedirectToAction(nameof(Index));
    }

  }
}