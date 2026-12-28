using System.ComponentModel.DataAnnotations;

namespace dotnet_trendyol.Areas.Admin.Models
{
    public class RoleEditModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Display(Name = "Rol Adı")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "{0} en az {2}, en fazla {1} karakter olmalıdır.")]
        public string RoleName { get; set; } = null!;
    }
}