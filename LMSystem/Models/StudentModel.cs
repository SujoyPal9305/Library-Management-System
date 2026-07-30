using System.ComponentModel.DataAnnotations;

namespace LMSystem.Models;

public class StudentModel
{
    [Key]
    public int StudentId { get; set; }
    [Required] public string? StudentName { get; set; }
    [Required] public string? Email { get; set; }
    [Required] public string? Phone { get; set; }
}