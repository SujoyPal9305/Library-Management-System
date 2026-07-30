using System.ComponentModel.DataAnnotations;

namespace LMSystem.ViewModels;

public class ForgotPasswordViewModel
{
    [Required, EmailAddress] public string? Email { get; set; }

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 4)]
    [Display(Name = "New Password")]
    public string? NewPassword { get; set; }

    [Required, DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm Password")]
    public string? ConfirmPassword { get; set; }
}