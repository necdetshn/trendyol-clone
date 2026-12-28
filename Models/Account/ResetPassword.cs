using System.ComponentModel.DataAnnotations;

namespace dotnet_trendyol.Models;

public class ResetPassword
{
    public string Token { get; set; } = null!;
    public string Email { get; set; } = null!;
    
    [Required(ErrorMessage = "{0} alanı zorunludur.")]
    [Display(Name = "Yeni Şifre")]
    [StringLength(50, MinimumLength = 8, ErrorMessage = "{0} en az {2}, en fazla {1} karakter olmalıdır.")]
    [DataType(DataType.Password)]
    public string? NewPassword { get; set; }

    [Required(ErrorMessage = "{0} alanı zorunludur.")]
    [Display(Name = "Yeni Şifre Tekrar")]
    [DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "Yeni şifreler eşleşmiyor.")]
    public string? ConfirmPassword { get; set; }
}