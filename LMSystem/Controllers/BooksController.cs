using LMSystem.Data;
using LMSystem.Models;
using LMSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers;

public class BooksController : Controller
{
    private readonly ApplicationDbContext _context;

    public BooksController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Books  (search + pagination)
    public async Task<IActionResult> Index(string? searchQuery, int page = 1)
    {
        try
        {
            int pageSize = 5;

            var booksQuery = _context.Books
                .Include(b => b.BorrowRecords)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var q = searchQuery.Trim().ToLower();
                booksQuery = booksQuery.Where(b =>
                    (b.Title != null && b.Title.ToLower().Contains(q)) ||
                    (b.Author != null && b.Author.ToLower().Contains(q)) ||
                    (b.ISBN != null && b.ISBN.ToLower().Contains(q)));
            }

            int totalItems = await booksQuery.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            if (page < 1) page = 1;
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var books = await booksQuery
                .OrderBy(b => b.BookId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vm = new BookListViewModel
            {
                Books = books,
                SearchQuery = searchQuery,
                CurrentPage = page,
                TotalPages = totalPages
            };
            return View(vm);
        }
        catch
        {
            TempData["ErrorMessage"] = "An error occurred while loading the books.";
            return View("Error");
        }
    }

    // GET: Books/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null || id == 0)
        {
            TempData["ErrorMessage"] = "Book ID was not provided.";
            return RedirectToAction(nameof(Index));
        }

        var book = await _context.Books.AsNoTracking().FirstOrDefaultAsync(m => m.BookId == id);
        if (book == null)
        {
            TempData["ErrorMessage"] = $"No book found with ID {id}.";
            return RedirectToAction(nameof(Index));
        }
        return View(book);
    }

    // GET: Books/Create
    public IActionResult Create() => View();

    // POST: Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (!ModelState.IsValid) return View(book);

        try
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Successfully added the book: {book.Title}.";
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            TempData["ErrorMessage"] = "An error occurred while adding the book.";
            return View(book);
        }
    }

    // GET: Books/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null || id == 0)
        {
            TempData["ErrorMessage"] = "Book ID was not provided for editing.";
            return RedirectToAction(nameof(Index));
        }

        var book = await _context.Books.AsNoTracking().FirstOrDefaultAsync(m => m.BookId == id);
        if (book == null)
        {
            TempData["ErrorMessage"] = $"No book found with ID {id}.";
            return RedirectToAction(nameof(Index));
        }
        return View(book);
    }

    // POST: Books/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (!ModelState.IsValid) return View(book);

        try
        {
            var existing = await _context.Books.FindAsync(id);
            if (existing == null)
            {
                TempData["ErrorMessage"] = $"No book found with ID {id}.";
                return RedirectToAction(nameof(Index));
            }

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.ISBN = book.ISBN;
            existing.PublishedDate = book.PublishedDate;
            existing.CoverImageUrl = book.CoverImageUrl;
            existing.Description = book.Description;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Successfully updated the book: {book.Title}.";
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            TempData["ErrorMessage"] = "An error occurred while updating the book.";
            return View("Error");
        }
    }

    // GET: Books/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null || id == 0)
        {
            TempData["ErrorMessage"] = "Book ID was not provided for deletion.";
            return RedirectToAction(nameof(Index));
        }

        var book = await _context.Books.AsNoTracking().FirstOrDefaultAsync(m => m.BookId == id);
        if (book == null)
        {
            TempData["ErrorMessage"] = $"No book found with ID {id}.";
            return RedirectToAction(nameof(Index));
        }
        return View(book);
    }

    // POST: Books/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                TempData["ErrorMessage"] = $"No book found with ID {id}.";
                return RedirectToAction(nameof(Index));
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Successfully deleted the book: {book.Title}.";
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            TempData["ErrorMessage"] = "An error occurred while deleting the book.";
            return View("Error");
        }
    }

    private bool BookExists(int id) => _context.Books.Any(e => e.BookId == id);
}