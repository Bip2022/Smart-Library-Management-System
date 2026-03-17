using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryMgntSystem.Data;
using LibraryMgntSystem.Models;
using System.Linq.Expressions;

namespace LibraryMgntSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;

        public MemberController(AppDbContext context)
        {
            _context = context;
        }

        // LIST
        public async Task<IActionResult> Index(string searchString)
        {
            // IQueryable allows filtering before executing query
            var members = _context.Members.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                string lowerSearch = searchString.ToLower();
                members = members.Where(m =>
                    m.MemberType.ToString().ToLower().Contains(lowerSearch) ||
                    (m.PhoneNumber != null && m.PhoneNumber.Contains(searchString))
                );
            }
            ViewBag.SearchString = searchString; // send to view
            return View(await members.ToListAsync());
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Member member)
        {
            if (ModelState.IsValid)
            {
                // Check if member already exists based on FullName + PhoneNumber + Email
                bool exists = await _context.Members.AnyAsync(m =>
                    m.FullName == member.FullName &&
                    m.PhoneNumber == member.PhoneNumber &&
                    m.Email == member.Email
                );

                if (exists)
                {

                    // Duplicate found → do NOT create new member
                    TempData["ErrorMessage"] = "This member already exists with same Name, Phone, and Email.";
                    return View(member);
                }

                // If not duplicate, set MembershipDate and save
                member.MembershipDate = DateTime.Now;

                _context.Add(member);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Member created successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        // DETAILS
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var member = await _context.Members
                .Include(m => m.BookIssues)
                .ThenInclude(bi => bi.Book)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null) return NotFound();

            // Filter only borrowed books (not returned)
            member.BookIssues = member.BookIssues?
                .Where(bi => !bi.IsReturned)
                .ToList() ?? new List<BookIssue>();

            return View(member);
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();

            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Member member)
        {
            if (id != member.Id) return NotFound();

            if (!ModelState.IsValid)
                return View(member);

            try
            {
                // Fetch existing member from database
                var existingMember = await _context.Members.FindAsync(id);
                if (existingMember == null) return NotFound();

                // Check if any changes were made
                bool isChanged =
                    existingMember.FullName != member.FullName ||
                    existingMember.Email != member.Email ||
                    existingMember.PhoneNumber != member.PhoneNumber ||
                    existingMember.MemberType != member.MemberType;

                if (isChanged)
                {
                    // Update values
                    existingMember.FullName = member.FullName;
                    existingMember.Email = member.Email;
                    existingMember.PhoneNumber = member.PhoneNumber;
                    existingMember.MemberType = member.MemberType;

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Member updated successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "No changes detected. Member not updated.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = "Unable to save changes. Try again.";
                return View(member);
            }
        }
        // DELETE
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var member = await _context.Members
          .Include(m => m.BookIssues)
          .ThenInclude(bi => bi.Book)
          .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null) return NotFound();

            return View(member);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();

            // 🔴 Check BookIssues
            var hasIssues = _context.BookIssues.Any(bi => bi.MemberId == id);

            if (hasIssues)
            {
                TempData["ErrorMessage"] = "Cannot delete member. This member has issue history!";
                return RedirectToAction(nameof(Index));
            }

            // 🔴 Check BookReservations
            var hasReservations = _context.BookReservations.Any(br => br.MemberId == id);

            if (hasReservations)
            {
                TempData["ErrorMessage"] = "Cannot delete member. This member has reservations!";
                return RedirectToAction(nameof(Index));
            }

            // 🔴 Check Fines
            var hasFines = _context.Fines.Any(br =>br.MemberId ==id);

            if (hasFines)
            {
                TempData["ErrorMessage"] = "Cannot delete book. Fines are associated with this Members!";
                return RedirectToAction(nameof(Index));
            }



            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Member deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}