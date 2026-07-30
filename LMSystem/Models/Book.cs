using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace LMSystem.Models;

public class Book
{
    [BindNever] public int BookId { get; set; }
    [Required] public string? Title { get; set; }
    [Required] public string? Author { get; set; }
    [Required] public string? ISBN { get; set; }
    [DataType(DataType.Date)] public DateTime PublishedDate { get; set; }
    [BindNever] public bool IsAvailable { get; set; } = true;

    [Display(Name = "Cover Image URL")]
    public string? CoverImageUrl { get; set; }
    public string? Description { get; set; }

    public ICollection<BorrowRecord>? BorrowRecords { get; set; }
}