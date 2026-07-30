using LMSystem.Data;
using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers;

public class NewspapersController : Controller
{
    private readonly ApplicationDbContext _context;
    public NewspapersController(ApplicationDbContext context) { _context = context; }

    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        int pageSize = 5;
        var query = _context.Newspapers.AsNoTracking();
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
    public async Task<IActionResult> Create(Newspaper item)
    {
        if (!ModelState.IsValid) return View(item);
        _context.Newspapers.Add(item);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Newspaper added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) { TempData["ErrorMessage"] = "Id not provided."; return RedirectToAction(nameof(Index)); }
        var item = await _context.Newspapers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) { TempData["ErrorMessage"] = "Not found."; return RedirectToAction(nameof(Index)); }
        return View(item);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) { TempData["ErrorMessage"] = "Id not provided."; return RedirectToAction(nameof(Index)); }
        var item = await _context.Newspapers.FindAsync(id);
        if (item == null) { TempData["ErrorMessage"] = "Not found."; return RedirectToAction(nameof(Index)); }
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Newspaper item)
    {
        if (!ModelState.IsValid) return View(item);
        var existing = await _context.Newspapers.FindAsync(item.Id);
        if (existing == null) { TempData["ErrorMessage"] = "Not found."; return RedirectToAction(nameof(Index)); }
        existing.Title = item.Title;
        existing.Publisher = item.Publisher;
        existing.PublishedDate = item.PublishedDate;
        existing.IsAvailable = item.IsAvailable;
        existing.ImageUrl = item.ImageUrl;
        existing.PublisherLogoUrl = item.PublisherLogoUrl;
        existing.Description = item.Description;
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Newspaper updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) { TempData["ErrorMessage"] = "Id not provided."; return RedirectToAction(nameof(Index)); }
        var item = await _context.Newspapers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) { TempData["ErrorMessage"] = "Not found."; return RedirectToAction(nameof(Index)); }
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.Newspapers.FindAsync(id);
        if (item != null)
        {
            _context.Newspapers.Remove(item);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Newspaper deleted.";
        }
        return RedirectToAction(nameof(Index));
    }
}