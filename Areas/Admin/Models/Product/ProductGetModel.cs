namespace dotnet_trendyol.Areas.Admin.Models
{
    public class ProductGetModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public double Price { get; set; }
        public string? Image { get; set; }
        public bool IsActive { get; set; }
        public string? CategoryName { get; set; }
    }
}
