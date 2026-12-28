using System.ComponentModel.DataAnnotations;

namespace dotnet_trendyol.Areas.Admin.Models
{
    public class UserEditModel
    {
        public string Id { get; set; } = null!;

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "Kullanıcı Adı")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "{0} en az {2}, en fazla {1} karakter olmalıdır.")]
        [RegularExpression("^[a-zA-Z0-9]*$", ErrorMessage = "{0} sadece harf ve rakamlardan oluşabilir.")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "E-Posta")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; } = null!;


        [Display(Name = "Yeni Şifre")]
        [StringLength(50, MinimumLength = 8, ErrorMessage = "{0} en az {2}, en fazla {1} karakter olmalıdır.")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Display(Name = "Şifre Tekrar")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor.")]
        public string? ConfirmPassword { get; set; }

        [Display(Name = "Cinsiyet (İsteğe bağlı)")]
        public string? Gender { get; set; }

        [Display(Name = "Roller")]
        public List<string>? Roles { get; set; }
    }
}

