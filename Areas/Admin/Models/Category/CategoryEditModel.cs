using System.ComponentModel.DataAnnotations;

namespace dotnet_trendyol.Areas.Admin.Models
{
    public class CategoryEditModel
    {
        public int Id { get; set; }
        
        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "{0} alanı boş bırakılamaz!")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "{0} en az {2}, en fazla {1} karakter olmalıdır.")]
        public string Name { get; set; } = null!;

        [Display(Name = "URL")]
        [Required(ErrorMessage = "{0} alanı boş bırakılamaz!")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "{0} en az {2}, en fazla {1} karakter olmalıdır.")]
        public string Url { get; set; } = null!;
    }
}
