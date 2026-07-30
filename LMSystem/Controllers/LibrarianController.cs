using LMSystem.Data;
using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers;

public class LibrarianController : Controller
{
    private readonly ApplicationDbContext _context;
    public LibrarianController(ApplicationDbContext context) { _context = context; }

    public async Task<IActionResult> Index(string? searchTerm, int page = 1)
    {
        int pageSize = 5;
        var query = _context.Librarians.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var q = searchTerm.Trim().ToLower();
            query = query.Where(l =>
                (l.Name != null && l.Name.ToLower().Contains(q)) ||
                (l.Phone != null && l.Phone.ToLower().Contains(q)));
        }
        int total = await query.CountAsync();
        int totalPages = (int)Math.Ceiling((double)total / pageSize);
        if (page < 1) page = 1;
        if (totalPages > 0 && page > totalPages) page = totalPages;

        var items = await query.OrderBy(l => l.LibrarianId)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewData["SearchTerm"] = searchTerm;
        ViewData["CurrentPage"] = page;
        ViewData["TotalPages"] = totalPages;
        return View(items);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LibrarianModel model)
    {
        if (!ModelState.IsValid) return View(model);
        _context.Librarians.Add(model);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Librarian added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var lib = await _context.Librarians.FindAsync(id);
        if (lib == null) { TempData["ErrorMessage"] = "Librarian not found."; return RedirectToAction(nameof(Index)); }
        return View(lib);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(LibrarianModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var existing = await _context.Librarians.FindAsync(model.LibrarianId);
        if (existing == null) { TempData["ErrorMessage"] = "Librarian not found."; return RedirectToAction(nameof(Index)); }
        existing.Name = model.Name;
        existing.Age = model.Age;
        existing.Phone = model.Phone;
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Librarian updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var lib = await _context.Librarians.FindAsync(id);
        if (lib != null)
        {
            _context.Librarians.Remove(lib);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Librarian deleted.";
        }
        return RedirectToAction(nameof(Index));
    }
}