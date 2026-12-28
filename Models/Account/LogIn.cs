using System.ComponentModel.DataAnnotations;

namespace dotnet_trendyol.Models;

public class LogIn
{
    [Required(ErrorMessage = "{0} alanı zorunludur.")]
    [Display(Name = "E-Posta")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = null!;


    [Required(ErrorMessage = "{0} alanı zorunludur.")]
    [Display(Name = "Şifre")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Display(Name = "Beni Hatırla")]
    public bool RememberMe { get; set; }
}
