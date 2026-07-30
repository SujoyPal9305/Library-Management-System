using LMSystem.Data;
using LMSystem.Models;
using LMSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers;

public class BorrowController : Controller
{
    private readonly ApplicationDbContext _context;
    public BorrowController(ApplicationDbContext context) { _context = context; }

    // GET: Borrow  (all borrow records)
    public async Task<IActionResult> Index()
    {
        var records = await _context.BorrowRecords
            .Include(b => b.Book)
            .AsNoTracking()
            .OrderByDescending(b => b.BorrowDate)
            .ToListAsync();
        return View(records);
    }

    // GET: Borrow/Create?bookId=5
    public async Task<IActionResult> Create(int? bookId)
    {
        if (bookId == null || bookId == 0)
        {
            TempData["ErrorMessage"] = "Book ID was not provided for borrowing.";
            return RedirectToAction("Index", "Books");
        }
        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
        {
            TempData["ErrorMessage"] = $"No book found with ID {bookId}.";
            return RedirectToAction("Index", "Books");
        }
        if (!book.IsAvailable)
        {
            TempData["ErrorMessage"] = $"The book '{book.Title}' is currently not available.";
            return View("BookNotAvailable");
        }
        return View(new BorrowViewModel { BookId = book.BookId, BookTitle = book.Title });
    }

    // POST: Borrow/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BorrowViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var book = await _context.Books.FindAsync(model.BookId);
        if (book == null)
        {
            TempData["ErrorMessage"] = $"No book found with ID {model.BookId}.";
            return RedirectToAction("Index", "Books");
        }
        if (!book.IsAvailable)
        {
            TempData["ErrorMessage"] = $"The book '{book.Title}' is already borrowed.";
            return View("BookNotAvailable");
        }

        var record = new BorrowRecord
        {
            BookId = book.BookId,
            BorrowerName = model.BorrowerName,
            BorrowerEmail = model.BorrowerEmail,
            Phone = model.Phone,
            BorrowDate = DateTime.Now
        };
        book.IsAvailable = false;
        _context.BorrowRecords.Add(record);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Successfully borrowed the book: {book.Title}.";
        return RedirectToAction("Index", "Books");
    }

    // GET: Borrow/Return?borrowRecordId=5
    public async Task<IActionResult> Return(int? borrowRecordId)
    {
        if (borrowRecordId == null || borrowRecordId == 0)
        {
            TempData["ErrorMessage"] = "Borrow Record ID was not provided.";
            return RedirectToAction("Index", "Books");
        }
        var record = await _context.BorrowRecords.Include(b => b.Book)
            .FirstOrDefaultAsync(b => b.BorrowRecordId == borrowRecordId);
        if (record == null)
        {
            TempData["ErrorMessage"] = $"No borrow record found with ID {borrowRecordId}.";
            return RedirectToAction("Index", "Books");
        }
        if (record.ReturnDate != null)
        {
            TempData["ErrorMessage"] = $"The borrow record for '{record.Book?.Title}' has already been returned.";
            return View("AlreadyReturned");
        }
        return View(new ReturnViewModel
        {
            BorrowRecordId = record.BorrowRecordId,
            BookTitle = record.Book?.Title,
            BorrowerName = record.BorrowerName,
            BorrowDate = record.BorrowDate
        });
    }

    // POST: Borrow/Return
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(ReturnViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var record = await _context.BorrowRecords.Include(b => b.Book)
            .FirstOrDefaultAsync(b => b.BorrowRecordId == model.BorrowRecordId);
        if (record == null)
        {
            TempData["ErrorMessage"] = $"No borrow record found with ID {model.BorrowRecordId}.";
            return RedirectToAction("Index", "Books");
        }
        if (record.ReturnDate != null)
        {
            TempData["ErrorMessage"] = "This book has already been returned.";
            return View("AlreadyReturned");
        }

        record.ReturnDate = DateTime.Now;
        if (record.Book != null) record.Book.IsAvailable = true;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Successfully returned the book: {record.Book?.Title}.";
        return RedirectToAction("Index", "Books");
    }
}