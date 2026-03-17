using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryMgntSystem.Data;
using LibraryMgntSystem.Models;

namespace LibraryMgntSystem.Controllers
{
  public class CategoryController : Controller
  {
    private readonly AppDbContext _context;
    public CategoryController(AppDbContext context)
    {
      _context = context;
    }
    //GET:CATEGORY/INDEX
    public async Task<IActionResult> Index()
    {
      var categories = await _context.Categories.Include(c => c.Books).ToListAsync();
      return View(categories);
    }
    //GET:CATEGORY/CREATE
    public IActionResult Create()
    {
      return View();
    }
    //POST:CATEGORY/CREATE
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
      if (ModelState.IsValid)
      {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        // Set TempData for Toastr
        TempData["SuccessMessage"] = "Category created successfully!";
        return RedirectToAction(nameof(Index));
      }
      return View(category);
    }
    //GET:CATEGORY/EDIT
    public async Task<IActionResult> Edit(int? id)
    {
      if (id == null || id == 0) return NotFound();

      var category = await _context.Categories.FindAsync(id);
      if (category == null) return NotFound();
      return View(category);
    }
    //POST:CATEGORY/EDIT
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
      if (id != category.Id)
        return NotFound();

      if (!ModelState.IsValid)
        return View(category);

      try
      {
        var existingCategory = await _context.Categories.FindAsync(id);
        if (existingCategory == null)
          return NotFound();

        // Check if anything changed
        bool isChanged =
            existingCategory.Name != category.Name ||
            existingCategory.Description != category.Description;

        if (isChanged)
        {
          // Update Value
          existingCategory.Name = category.Name;
          existingCategory.Description = category.Description;

          _context.Update(existingCategory);
          await _context.SaveChangesAsync();

          TempData["SuccessMessage"] = "Category updated successfully!";
        }
        else
        {
          TempData["ErrorMessage"] = "No changes made.";
        }

        return RedirectToAction(nameof(Index));
      }
      catch (DbUpdateException)
      {
        TempData["ErrorMessage"] = "Unable to save changes. Try again.";
        return View(category);
      }
    }

    //GET: Category (Details)
    public async Task<IActionResult> Details(int? id)
    {
      if (id == null)
        return NotFound();

      var category = await _context.Categories.FindAsync(id);

      if (category == null)
        return NotFound();

      return View(category);
    }

    //GET:CATEGORY/DELETE
    public async Task<IActionResult> Delete(int? id)
    {
      if (id == null) return NotFound();

      var category = await _context.Categories.Include(c => c.Books).FirstOrDefaultAsync(c => c.Id == id);

      if (category == null) return NotFound();
      return View(category);
    }

    //POST:CATEGORY/DELETE
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
      var category = await _context.Categories.FindAsync(id);
      if (category == null) return NotFound();

      // 🔴 Check if any books exist in this category
      var hasBooks = _context.Books.Any(b => b.CategoryId == id);

      if (hasBooks)
      {
        TempData["ErrorMessage"] = "Cannot delete category. Please delete related books first!";
        return RedirectToAction(nameof(Index));
      }

      _context.Categories.Remove(category);
      await _context.SaveChangesAsync();

      TempData["SuccessMessage"] = "Category deleted successfully!";
      return RedirectToAction(nameof(Index));
    }
  }
}