namespace LMSystem.Models;

public class DashboardModel
{
    public int TotalStudents { get; set; }
    public int TotalBooks { get; set; }
    public int TotalLibrarians { get; set; }
    public int TotalBorrowings { get; set; }
    public int TotalMagazines { get; set; }
    public int TotalNewspapers { get; set; }
    public List<Book> FeaturedBooks { get; set; } = new();
    public string? UserName { get; set; }
}