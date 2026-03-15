using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryMgntSystem.Data;
using LibraryMgntSystem.Models;

namespace LibraryMgntSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Total books
            ViewBag.TotalBooks = await _context.Books.CountAsync();

            // Total categories
            ViewBag.TotalCategories = await _context.Categories.CountAsync();

            // Available books
            ViewBag.AvailableBooks = await _context.Books.CountAsync(b => b.Available);

            // Total members
            ViewBag.TotalMembers = await _context.Members.CountAsync();

            // Members by type
            ViewBag.TotalStudents = await _context.Members.CountAsync(m => m.MemberType == MemberType.Student);
            ViewBag.TotalTeachers = await _context.Members.CountAsync(m => m.MemberType == MemberType.Staff);
            ViewBag.TotalGuests = await _context.Members.CountAsync(m => m.MemberType == MemberType.Guest);

            // Total books issued
            ViewBag.TotalIssuedBooks = await _context.BookIssues.CountAsync();

            // Total books reserved
            ViewBag.TotalReservedBooks = await _context.BookReservations.CountAsync(r => r.Status == "Reserved");

            return View();
        }
    }
}