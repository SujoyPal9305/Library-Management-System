using System.ComponentModel.DataAnnotations;

namespace LMSystem.Models;

public class LibrarianModel
{
    [Key]
    public int LibrarianId { get; set; }
    [Required] public string? Name { get; set; }
    public int Age { get; set; }
    [Required] public string? Phone { get; set; }
}