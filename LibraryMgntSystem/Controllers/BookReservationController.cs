using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryMgntSystem.Models;
using LibraryMgntSystem.Data;

namespace LibraryMgntSystem.Controllers
{
  public class BookReservationController : Controller
  {
    private readonly AppDbContext _context;

    public BookReservationController(AppDbContext context)
    {
      _context = context;
    }


    // GET: BookReservation
    public async Task<IActionResult> Index(string searchString, DateTime? reservationDate)
    {
      // Start queryable including Book and Member
      var reservationsQuery = _context.BookReservations
          .Include(r => r.Book)
          .Include(r => r.Member)
          .AsQueryable();

      // Filter by search string (book title or member name)
      if (!string.IsNullOrEmpty(searchString))
      {
        string lowerSearch = searchString.ToLower();
        reservationsQuery = reservationsQuery.Where(r =>
            r.Book.Title.ToLower().Contains(lowerSearch) ||
            r.Member.FullName.ToLower().Contains(lowerSearch)
        );
      }

      // Filter by ReserveDate
      if (reservationDate.HasValue)
      {
        reservationsQuery = reservationsQuery.Where(r => r.ReserveDate.Date == reservationDate.Value.Date);
      }

      var reservations = await reservationsQuery.ToListAsync();

      // Pass TempData messages
      ViewBag.SearchString = searchString;
      ViewBag.ReserveDate = reservationDate;

      return View(reservations);
    }

    // GET: BookReservation/Create
    public IActionResult Create()
    {
      ViewBag.Books = new SelectList(_context.Books, "Id", "Title");
      ViewBag.Members = new SelectList(_context.Members, "Id", "FullName");
      return View();
    }

    // POST: BookReservation/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int bookId, int memberId)
    {
      if (!ModelState.IsValid) return View();

      // Check if the book is already reserved by the same member
      bool alreadyReserved = _context.BookReservations
          .Any(r => r.BookId == bookId && r.MemberId == memberId && r.Status == "Reserved");

      if (alreadyReserved)
      {
        TempData["ErrorMessage"] = "This book is already reserved by you.";
        ViewBag.Books = _context.Books.ToList();
        ViewBag.Members = _context.Members.ToList();
        return View();
      }

      var reservation = new BookReservation
      {
        BookId = bookId,
        MemberId = memberId,
        ReserveDate = DateTime.Now,
        Status = "Reserved"
      };

      _context.BookReservations.Add(reservation);
      await _context.SaveChangesAsync();
      TempData["SuccessMessage"] = "Book reserved successfully.";
      return RedirectToAction(nameof(Index));
    }

    // GET: BookReservation/Details/5
    public async Task<IActionResult> Details(int? id)
    {
      if (id == null)
      {
        return NotFound();
      }

      var reservation = await _context.BookReservations
          .Include(r => r.Book)
          .Include(r => r.Member)
          .FirstOrDefaultAsync(r => r.Id == id);

      if (reservation == null)
      {
        return NotFound();
      }

      return View(reservation);
    }


    // GET: BookReservation/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
      if (id == null) return NotFound();

      var reservation = await _context.BookReservations
          .Include(br => br.Book)
          .Include(br => br.Member)
          .FirstOrDefaultAsync(br => br.Id == id);

      if (reservation == null) return NotFound();

      ViewBag.Books = new SelectList(_context.Books, "Id", "Title", reservation.BookId);
      ViewBag.Members = new SelectList(_context.Members, "Id", "FullName", reservation.MemberId);

      return View(reservation);
    }

    // POST: BookReservation/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BookReservation reservation)
    {
      if (id != reservation.Id) return NotFound();

      var existingReservation = await _context.BookReservations
          .FirstOrDefaultAsync(br => br.Id == id);

      if (existingReservation == null) return NotFound();

      if (ModelState.IsValid)
      {
        bool isChanged =
            existingReservation.BookId != reservation.BookId ||
            existingReservation.ReserveDate.Date != reservation.ReserveDate.Date ||
            existingReservation.Status != reservation.Status;

        if (isChanged)
        {
          existingReservation.BookId = reservation.BookId;
          existingReservation.ReserveDate = reservation.ReserveDate;
          existingReservation.Status = reservation.Status;

          await _context.SaveChangesAsync();
          TempData["SuccessMessage"] = "Reservation updated successfully.";
        }
        else
        {
          TempData["ErrorMessage"] = "No changes were made.";
        }

        return RedirectToAction(nameof(Index));
      }

      ViewBag.Books = new SelectList(_context.Books, "Id", "Title", reservation.BookId);
      ViewBag.Members = new SelectList(_context.Members, "Id", "FullName", reservation.MemberId);

      return View(reservation);
    }
    // GET: BookReservation/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
      if (id == null) return NotFound();

      var reservation = await _context.BookReservations
          .Include(r => r.Book)
          .Include(r => r.Member)
          .FirstOrDefaultAsync(m => m.Id == id);

      if (reservation == null) return NotFound();

      return View(reservation);
    }

    // POST: BookReservation/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
      var reservation = await _context.BookReservations.FindAsync(id);
      if (reservation == null) return NotFound();

      _context.BookReservations.Remove(reservation);
      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "Reserved Book deleted successfully";
      return RedirectToAction(nameof(Index));
    }
  }
}

