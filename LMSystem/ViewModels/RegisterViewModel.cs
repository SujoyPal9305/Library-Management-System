using System.ComponentModel.DataAnnotations;

namespace LMSystem.ViewModels;

public class RegisterViewModel
{
    [Required, EmailAddress] public string? Email { get; set; }

    [Required, StringLength(50, MinimumLength = 3)]
    [Display(Name = "Username")]
    public string? Username { get; set; }

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 4)]
    public string? Password { get; set; }

    [Required, DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm Password")]
    public string? ConfirmPassword { get; set; }
}