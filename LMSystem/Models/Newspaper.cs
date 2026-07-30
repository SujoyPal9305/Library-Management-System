using System.ComponentModel.DataAnnotations;

namespace LMSystem.Models;

public class Newspaper
{
    public int Id { get; set; }
    [Required] public string? Title { get; set; }
    [Required] public string? Publisher { get; set; }
    [DataType(DataType.Date)] public DateTime PublishedDate { get; set; }
    public bool IsAvailable { get; set; } = true;

    [Display(Name = "Cover Image URL")]
    public string? ImageUrl { get; set; }
    [Display(Name = "Publisher Logo URL")]
    public string? PublisherLogoUrl { get; set; }
    public string? Description { get; set; }
}