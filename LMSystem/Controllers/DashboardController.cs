using LMSystem.Data;
using LMSystem.Filters;
using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers;

[ServiceFilter(typeof(AuthCheckFilter))]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    public DashboardController(ApplicationDbContext context) { _context = context; }

    public async Task<IActionResult> Index()
    {
        var model = new DashboardModel
        {
            UserName = HttpContext.Session.GetString("Username"),
            TotalStudents = await _context.Students.CountAsync(),
            TotalBooks = await _context.Books.CountAsync(),
            TotalLibrarians = await _context.Librarians.CountAsync(),
            TotalBorrowings = await _context.BorrowRecords.CountAsync(),
            TotalMagazines = await _context.Magazines.CountAsync(),
            TotalNewspapers = await _context.Newspapers.CountAsync(),
            FeaturedBooks = await _context.Books.AsNoTracking()
                .OrderBy(b => b.BookId).Take(6).ToListAsync()
        };
        return View(model);
    }
}