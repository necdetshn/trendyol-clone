using System.ComponentModel.DataAnnotations;

namespace dotnet_trendyol.Areas.Admin.Models
{
    public class ProductEditModel
    {
        public int Id { get; set; }

        [Display(Name = "Ürün Adı")]
        [Required(ErrorMessage = "{0} alanı boş bırakılamaz!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "{0} en az {2}, en fazla {1} karakter olmalıdır.")]
        public string Name { get; set; } = null!;

        [Display(Name = "Açıklama")]
        [StringLength(500, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
        public string? Explanation { get; set; }

        [Display(Name = "Fiyat")]
        [Required(ErrorMessage = "{0} alanı zorunludur.")]
        [Range(0.01, 1000000, ErrorMessage = "Geçerli bir {0} giriniz.")]
        public double Price { get; set; }

        [Display(Name = "Kategori")]
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir kategori seçiniz.")]
        public int CategoryId { get; set; }

        [Display(Name = "Aktif mi?")]
        public bool IsActive { get; set; }

        [Display(Name = "Ürün Görseli")]
        [DataType(DataType.Upload)]
        public IFormFile? ImageFile { get; set; }

        public string? ImageName { get; set; }
    }
}
