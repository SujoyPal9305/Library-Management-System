using LMSystem.Data;
using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers;

public class StudentController : Controller
{
    private readonly ApplicationDbContext _context;
    public StudentController(ApplicationDbContext context) { _context = context; }

    public async Task<IActionResult> Index(string? searchTerm, int page = 1)
    {
        int pageSize = 5;
        var query = _context.Students.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var q = searchTerm.Trim().ToLower();
            query = query.Where(s =>
                (s.StudentName != null && s.StudentName.ToLower().Contains(q)) ||
                (s.Email != null && s.Email.ToLower().Contains(q)) ||
                (s.Phone != null && s.Phone.ToLower().Contains(q)));
        }
        int total = await query.CountAsync();
        int totalPages = (int)Math.Ceiling((double)total / pageSize);
        if (page < 1) page = 1;
        if (totalPages > 0 && page > totalPages) page = totalPages;

        var students = await query.OrderBy(s => s.StudentId)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        ViewData["SearchTerm"] = searchTerm;
        ViewData["CurrentPage"] = page;
        ViewData["TotalPages"] = totalPages;
        return View(students);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentModel model)
    {
        if (!ModelState.IsValid) return View(model);
        _context.Students.Add(model);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Student added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null) { TempData["ErrorMessage"] = "Student not found."; return RedirectToAction(nameof(Index)); }
        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(StudentModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var existing = await _context.Students.FindAsync(model.StudentId);
        if (existing == null) { TempData["ErrorMessage"] = "Student not found."; return RedirectToAction(nameof(Index)); }
        existing.StudentName = model.StudentName;
        existing.Email = model.Email;
        existing.Phone = model.Phone;
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Student updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student != null)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Student deleted.";
        }
        return RedirectToAction(nameof(Index));
    }
}