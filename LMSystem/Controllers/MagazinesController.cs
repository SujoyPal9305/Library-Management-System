using LMSystem.Data;
using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers;

public class MagazinesController : Controller
{
    private readonly ApplicationDbContext _context;
    public MagazinesController(ApplicationDbContext context) { _context = context; }

    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        int pageSize = 5;
        var query = _context.Magazines.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var q = searchString.Trim().ToLower();
            query = query.Where(p =>
                (p.Title != null && p.Title.ToLower().Contains(q)) ||
                (p.Publisher != null && p.Publisher.ToLower().Contains(q)));
        }
        int total = await query.CountAsync();
        int totalPages = (int)Math.Ceiling((double)total / pageSize);
        if (pageNumber < 1) pageNumber = 1;
        if (totalPages > 0 && pageNumber > totalPages) pageNumber = totalPages;

        var items = await query.OrderBy(p => p.Id)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewData["CurrentFilter"] = searchString;
        ViewData["PageNumber"] = pageNumber;
        ViewData["TotalPages"] = totalPages;
        return View(items);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Magazine item)
    {
        if (!ModelState.IsValid) return View(item);
        _context.Magazines.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Magazine added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) { TempData["ErrorMessage"] = "Id not provided."; return RedirectToAction(nameof(Index)); }
        var item = await _context.Magazines.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) { TempData["ErrorMessage"] = "Not found."; return RedirectToAction(nameof(Index)); }
        return View(item);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) { TempData["ErrorMessage"] = "Id not provided."; return RedirectToAction(nameof(Index)); }
        var item = await _context.Magazines.FindAsync(id);
        if (item == null) { TempData["ErrorMessage"] = "Not found."; return RedirectToAction(nameof(Index)); }
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Magazine item)
    {
        if (!ModelState.IsValid) return View(item);
        var existing = await _context.Magazines.FindAsync(item.Id);
        if (existing == null) { TempData["ErrorMessage"] = "Not found."; return RedirectToAction(nameof(Index)); }
        existing.Title = item.Title;
        existing.Publisher = item.Publisher;
        existing.PublishedDate = item.PublishedDate;
        existing.IsAvailable = item.IsAvailable;
        existing.ImageUrl = item.ImageUrl;
        existing.PublisherLogoUrl = item.PublisherLogoUrl;
        existing.Description = item.Description;
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Magazine updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) { TempData["ErrorMessage"] = "Id not provided."; return RedirectToAction(nameof(Index)); }
        var item = await _context.Magazines.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) { TempData["ErrorMessage"] = "Not found."; return RedirectToAction(nameof(Index)); }
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.Magazines.FindAsync(id);
        if (item != null)
        {
            _context.Magazines.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Magazine deleted.";
        }
        return RedirectToAction(nameof(Index));
    }
}