using LMSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<BorrowRecord> BorrowRecords => Set<BorrowRecord>();
    public DbSet<StudentModel> Students => Set<StudentModel>();
    public DbSet<LibrarianModel> Librarians => Set<LibrarianModel>();
    public DbSet<Magazine> Magazines => Set<Magazine>();
    public DbSet<Newspaper> Newspapers => Set<Newspaper>();
    public DbSet<AppUser> Users => Set<AppUser>();
}