using dotnet_trendyol.Models.User;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace dotnet_trendyol.Models;

public class DataContext : IdentityDbContext<User.User, Role, int>
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    public DbSet<Category> Categorys { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Cart> Carts { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().ToTable("Categorys");
        modelBuilder.Entity<Product>().ToTable("Product");

        modelBuilder.Entity<Cart>().HasData(new List<Cart>
        {
            new Cart { Id = 1, CustomerId = 2, ProductId = 30, Quantity = 2},
            new Cart { Id = 2, CustomerId = 2, ProductId = 32, Quantity = 3},
        });

        modelBuilder.Entity<Category>().HasData(
            new List<Category> 
            {
                new Category { Id = 1, Name = "Kadın", Url = "kadin" },
                new Category { Id = 2, Name = "Erkek", Url = "erkek" },
                new Category { Id = 3, Name = "Anne & Çocuk", Url = "anne-cocuk" },
                new Category { Id = 4, Name = "Ev & Yaşam", Url = "ev-yasam" },
                new Category { Id = 5, Name = "Süpermarket", Url = "supermarket" },
                new Category { Id = 6, Name = "Kozmetik", Url = "kozmetik" },
                new Category { Id = 7, Name = "Ayakkabı & Çanta", Url = "ayakkabi-canta" },
                new Category { Id = 8, Name = "Elektronik", Url = "elektronik" },
                new Category { Id = 9, Name = "Saat & Aksesuar", Url = "saat-aksesuar" },
                new Category { Id = 10, Name = "Spor & Outdoor", Url = "spor-outdoor" },
                new Category { Id = 11, Name = "Flaş Ürünler", Url = "flas-urunler" },
                new Category { Id = 12, Name = "Çok Satanlar", Url = "cok-satanlar" }
            });

        modelBuilder.Entity<Product>().HasData(
            new List<Product> 
            {
                new Product { Id = 1, Name = "ModaVista Kadın Mavi Beyaz Desenli Kısa Elbise", Price = 699.90, Image = "k1.webp", Explanation = "Kadın Mavi Beyaz Desenli Kısa Elbise. Katalog geliştirme için örnek ürün kaydı.", IsActive = false, CategoryId = 1 },
                new Product { Id = 2, Name = "ModaVista Kadın Düğmeli Uzun Elbise", Price = 799.90, Image = "k2.webp", Explanation = "Kadın Düğmeli Uzun Elbise. Katalog geliştirme için örnek ürün kaydı.", IsActive = false, CategoryId = 1 },
                new Product { Id = 3, Name = "Luna Style Kadın Yeşil Straplez Kısa Elbise", Price = 899.90, Image = "k3.webp", Explanation = "Kadın Yeşil Straplez Kısa Elbise. Katalog geliştirme için örnek ürün kaydı.", IsActive = false, CategoryId = 1 },
                new Product { Id = 4, Name = "Luna Style Kadın Siyah Beyaz Ekose Elbise", Price = 649.90, Image = "k4.webp", Explanation = "Kadın Siyah Beyaz Ekose Elbise. Katalog geliştirme için örnek ürün kaydı.", IsActive = false, CategoryId = 1 },
                new Product { Id = 5, Name = "Bella Moda Kadın Çiçek Desenli Uzun Elbise", Price = 749.90, Image = "k5.webp", Explanation = "Kadın Çiçek Desenli Uzun Elbise. Katalog geliştirme için örnek ürün kaydı.", IsActive = false, CategoryId = 1 },
                new Product { Id = 6, Name = "Bella Moda Kadın Kırmızı Askılı Uzun Elbise", Price = 849.90, Image = "k6.webp", Explanation = "Kadın Kırmızı Askılı Uzun Elbise. Katalog geliştirme için örnek ürün kaydı.", IsActive = false, CategoryId = 1 },
                new Product { Id = 7, Name = "Nova Wear Kadın Puantiyeli Askılı Elbise", Price = 599.90, Image = "k7.webp", Explanation = "Kadın Puantiyeli Askılı Elbise. Katalog geliştirme için örnek ürün kaydı.", IsActive = false, CategoryId = 1 },
                new Product { Id = 8, Name = "Nova Wear Kadın Bordo Uzun Kollu Elbise", Price = 699.90, Image = "k8.webp", Explanation = "Kadın Bordo Uzun Kollu Elbise. Katalog geliştirme için örnek ürün kaydı.", IsActive = false, CategoryId = 1 },
                new Product { Id = 9, Name = "Fashion Trends Erkek Mavi Kareli Uzun Kollu Gömlek", Price = 649.90, Image = "k9.webp", Explanation = "Erkek Mavi Kareli Uzun Kollu Gömlek. Katalog geliştirme için örnek ürün kaydı.", IsActive = false, CategoryId = 2 },
                new Product { Id = 10, Name = "Gigabyte Aorus Erkek Logolu Tişört", Price = 749.90, Image = "k10.webp", Explanation = "Aorus Erkek Logolu Tişört. Katalog geliştirme için örnek ürün kaydı.", IsActive = false, CategoryId = 2 },
                new Product { Id = 11, Name = "Classic Wear Erkek Ekose Desenli Gömlek", Price = 499.90, Image = "k11.webp", Explanation = "Erkek Ekose Desenli Gömlek. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 2 },
                new Product { Id = 12, Name = "Casual Comfort Erkek Çiçek Desenli Kısa Kollu Gömlek", Price = 599.90, Image = "k12.webp", Explanation = "Erkek Çiçek Desenli Kısa Kollu Gömlek. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 2 },
                new Product { Id = 13, Name = "Urban Chic Erkek Kareli Günlük Gömlek", Price = 699.90, Image = "k13.webp", Explanation = "Erkek Kareli Günlük Gömlek. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 2 },
                new Product { Id = 14, Name = "Nike Air Jordan 1 Kırmızı Siyah Erkek Spor Ayakkabı", Price = 3999.90, Image = "k14.webp", Explanation = "Air Jordan 1 Kırmızı Siyah Erkek Spor Ayakkabı. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 7 },
                new Product { Id = 15, Name = "Nike Erkek Beyzbol Ayakkabısı", Price = 3299.90, Image = "k15.webp", Explanation = "Erkek Beyzbol Ayakkabısı. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 7 },
                new Product { Id = 16, Name = "Puma Future Rider Erkek Spor Ayakkabı", Price = 2799.90, Image = "k16.webp", Explanation = "Future Rider Erkek Spor Ayakkabı. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 7 },
                new Product { Id = 17, Name = "Oball Kolay Kavranan Çıngıraklı Bebek Topu", Price = 549.90, Image = "k17.jpg", Explanation = "Kolay Kavranan Çıngıraklı Bebek Topu. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 3 },
                new Product { Id = 18, Name = "Manhattan Toy Winkel Kelebek Çıngırak ve Diş Kaşıyıcı", Price = 299.90, Image = "k18.jpg", Explanation = "Winkel Kelebek Çıngırak ve Diş Kaşıyıcı. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 3 },
                new Product { Id = 19, Name = "Winfun Renkli Bebek Aktivite Oyuncakları Seti", Price = 399.90, Image = "k19.jpg", Explanation = "Renkli Bebek Aktivite Oyuncakları Seti. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 3 },
                new Product { Id = 20, Name = "Hape Elma Tasarımlı Bebek Kavrama Oyuncağı", Price = 499.90, Image = "k20.jpg", Explanation = "Elma Tasarımlı Bebek Kavrama Oyuncağı. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 3 },
                new Product { Id = 21, Name = "Skip Hop Bulut Tasarımlı Duyusal Bebek Oyuncağı", Price = 249.90, Image = "k21.jpg", Explanation = "Bulut Tasarımlı Duyusal Bebek Oyuncağı. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 3 },
                new Product { Id = 22, Name = "MiniOyun Renkli Tırtıl Çıngırak ve Diş Kaşıyıcı", Price = 349.90, Image = "k22.jpg", Explanation = "Renkli Tırtıl Çıngırak ve Diş Kaşıyıcı. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 3 },
                new Product { Id = 23, Name = "MiniModa Kız Çocuk Yazlık Elbise", Price = 449.90, Image = "k23.webp", Explanation = "Kız Çocuk Yazlık Elbise. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 3 },
                new Product { Id = 24, Name = "MiniOyun Koala Pelüş Çıngıraklı Bebek Oyuncağı", Price = 549.90, Image = "k24.png", Explanation = "Koala Pelüş Çıngıraklı Bebek Oyuncağı. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 3 },
                new Product { Id = 25, Name = "Annibale Colombo Çift Kişilik Yatak ve Karyola", Price = 24999.90, Image = "k25.webp", Explanation = "Çift Kişilik Yatak ve Karyola. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 4 },
                new Product { Id = 26, Name = "Annibale Colombo Salon Koltuğu", Price = 32999.90, Image = "k26.webp", Explanation = "Salon Koltuğu. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 4 },
                new Product { Id = 27, Name = "Furniture Co. Ahşap Görünümlü Başucu Komodini", Price = 1999.90, Image = "k27.webp", Explanation = "Ahşap Görünümlü Başucu Komodini. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 4 },
                new Product { Id = 28, Name = "Knoll Saarinen Çalışma ve Toplantı Sandalyesi", Price = 5499.90, Image = "k28.webp", Explanation = "Saarinen Çalışma ve Toplantı Sandalyesi. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 4 },
                new Product { Id = 29, Name = "Bath Trends Aynalı Ahşap Banyo Dolabı ve Lavabo", Price = 12999.90, Image = "k29.webp", Explanation = "Aynalı Ahşap Banyo Dolabı ve Lavabo. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 4 },
                new Product { Id = 30, Name = "Evora Home Aile Ağacı Dekoratif Fotoğraf Çerçevesi", Price = 899.90, Image = "k30.webp", Explanation = "Aile Ağacı Dekoratif Fotoğraf Çerçevesi. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 4 },
                new Product { Id = 31, Name = "Evora Home Dekoratif Bitki Saksısı", Price = 999.90, Image = "k31.webp", Explanation = "Dekoratif Bitki Saksısı. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 4 },
                new Product { Id = 32, Name = "Evora Home Dekoratif Masa Lambası", Price = 749.90, Image = "k32.webp", Explanation = "Dekoratif Masa Lambası. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 4 },
                new Product { Id = 33, Name = "TazeSepet Taze Kırmızı Elma", Price = 69.90, Image = "k33.webp", Explanation = "Taze Kırmızı Elma. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 5 },
                new Product { Id = 34, Name = "TazeSepet Dana Biftek", Price = 699.90, Image = "k34.webp", Explanation = "Dana Biftek. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 5 },
                new Product { Id = 35, Name = "TazeSepet Tavuk Eti", Price = 199.90, Image = "k35.webp", Explanation = "Tavuk Eti. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 5 },
                new Product { Id = 36, Name = "MutfakPlus Yemeklik Sıvı Yağ", Price = 179.90, Image = "k36.webp", Explanation = "Yemeklik Sıvı Yağ. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 5 },
                new Product { Id = 37, Name = "TazeSepet Yumurta Paketi", Price = 119.90, Image = "k37.webp", Explanation = "Yumurta Paketi. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 5 },
                new Product { Id = 38, Name = "Doğa Sofrası Cam Kavanoz Bal", Price = 299.90, Image = "k38.webp", Explanation = "Cam Kavanoz Bal. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 5 },
                new Product { Id = 39, Name = "Doğa Sofrası İçme Sütü", Price = 49.90, Image = "k39.webp", Explanation = "İçme Sütü. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 5 },
                new Product { Id = 40, Name = "Nescafé Çözünebilir Kahve", Price = 229.90, Image = "k40.webp", Explanation = "Çözünebilir Kahve. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 5 },
                new Product { Id = 41, Name = "Essence Lash Princess Siyah Maskara", Price = 379.90, Image = "k41.webp", Explanation = "Lash Princess Siyah Maskara. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 6 },
                new Product { Id = 42, Name = "Glamour Beauty Aynalı Çok Renkli Göz Farı Paleti", Price = 129.90, Image = "k42.webp", Explanation = "Aynalı Çok Renkli Göz Farı Paleti. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 6 },
                new Product { Id = 43, Name = "Velvet Touch Yüz Makyajı Pudrası", Price = 229.90, Image = "k43.webp", Explanation = "Yüz Makyajı Pudrası. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 6 },
                new Product { Id = 44, Name = "Chic Cosmetics Kırmızı Ruj", Price = 329.90, Image = "k44.webp", Explanation = "Kırmızı Ruj. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 6 },
                new Product { Id = 45, Name = "Nail Couture Kırmızı Oje", Price = 429.90, Image = "k45.webp", Explanation = "Kırmızı Oje. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 6 },
                new Product { Id = 46, Name = "Attitude Super Leaves Sıvı El Sabunu", Price = 179.90, Image = "k46.webp", Explanation = "Super Leaves Sıvı El Sabunu. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 6 },
                new Product { Id = 47, Name = "Olay Ultra Moisture Shea Yağlı Duş Jeli", Price = 279.90, Image = "k47.webp", Explanation = "Ultra Moisture Shea Yağlı Duş Jeli. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 6 },
                new Product { Id = 48, Name = "Vaseline Men Yüz ve Vücut Losyonu", Price = 379.90, Image = "k48.webp", Explanation = "Men Yüz ve Vücut Losyonu. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 6 },
                new Product { Id = 49, Name = "Fashionista Kadın Mavi El Çantası", Price = 799.90, Image = "k49.webp", Explanation = "Kadın Mavi El Çantası. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 7 },
                new Product { Id = 50, Name = "Heshe Kadın Deri Omuz Çantası", Price = 899.90, Image = "k50.webp", Explanation = "Kadın Deri Omuz Çantası. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 7 },
                new Product { Id = 51, Name = "Prada Kadın El Çantası", Price = 999.90, Image = "k51.webp", Explanation = "Kadın El Çantası. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 7 },
                new Product { Id = 52, Name = "Urban Chic Kadın Beyaz Suni Deri Sırt Çantası", Price = 1099.90, Image = "k52.webp", Explanation = "Kadın Beyaz Suni Deri Sırt Çantası. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 7 },
                new Product { Id = 53, Name = "Elegance Collection Kadın Siyah El Çantası", Price = 849.90, Image = "k53.webp", Explanation = "Kadın Siyah El Çantası. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 7 },
                new Product { Id = 54, Name = "Comfort Trends Kadın Kahverengi Siyah Topuklu Ayakkabı", Price = 949.90, Image = "k54.webp", Explanation = "Kadın Kahverengi Siyah Topuklu Ayakkabı. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 7 },
                new Product { Id = 55, Name = "Calvin Klein Kadın Siyah Sandalet", Price = 1049.90, Image = "k55.webp", Explanation = "Kadın Siyah Sandalet. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 7 },
                new Product { Id = 56, Name = "Fashion Express Kadın Kırmızı Ayakkabı", Price = 799.90, Image = "k56.webp", Explanation = "Kadın Kırmızı Ayakkabı. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 7 },
                new Product { Id = 57, Name = "Apple MacBook Pro 14 İnç Uzay Grisi Dizüstü Bilgisayar", Price = 74999.90, Image = "k57.webp", Explanation = "MacBook Pro 14 İnç Uzay Grisi Dizüstü Bilgisayar. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 58, Name = "Asus Zenbook Pro Çift Ekranlı Dizüstü Bilgisayar", Price = 64999.90, Image = "k58.webp", Explanation = "Zenbook Pro Çift Ekranlı Dizüstü Bilgisayar. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 59, Name = "Apple AirPods Kablosuz Kulaklık", Price = 5999.90, Image = "k59.webp", Explanation = "AirPods Kablosuz Kulaklık. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 60, Name = "Apple AirPods Max Gümüş Kulak Üstü Kulaklık", Price = 19999.90, Image = "k60.webp", Explanation = "AirPods Max Gümüş Kulak Üstü Kulaklık. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 61, Name = "Apple iPhone Şarj Adaptörü ve Kablosu", Price = 999.90, Image = "k61.webp", Explanation = "iPhone Şarj Adaptörü ve Kablosu. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 62, Name = "Apple iPhone 13 Pro Akıllı Telefon", Price = 34999.90, Image = "k62.webp", Explanation = "iPhone 13 Pro Akıllı Telefon. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 63, Name = "Samsung Galaxy S10 Akıllı Telefon", Price = 8999.90, Image = "k63.webp", Explanation = "Galaxy S10 Akıllı Telefon. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 64, Name = "Samsung Galaxy Tab S8 Plus Gri Tablet", Price = 24999.90, Image = "k64.webp", Explanation = "Galaxy Tab S8 Plus Gri Tablet. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 65, Name = "Fashion Timepieces Kahverengi Deri Kayışlı Erkek Kol Saati", Price = 1499.90, Image = "k65.webp", Explanation = "Kahverengi Deri Kayışlı Erkek Kol Saati. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 9 },
                new Product { Id = 66, Name = "Longines Master Collection Erkek Kol Saati", Price = 1599.90, Image = "k66.webp", Explanation = "Master Collection Erkek Kol Saati. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 9 },
                new Product { Id = 67, Name = "Rolex Datejust Erkek Kol Saati", Price = 1349.90, Image = "k67.webp", Explanation = "Datejust Erkek Kol Saati. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 9 },
                new Product { Id = 68, Name = "IWC Ingenieur Otomatik Çelik Kol Saati", Price = 1449.90, Image = "k68.webp", Explanation = "Ingenieur Otomatik Çelik Kol Saati. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 9 },
                new Product { Id = 69, Name = "Fashion Gold Altın Rengi Kadın Kol Saati", Price = 1549.90, Image = "k69.webp", Explanation = "Altın Rengi Kadın Kol Saati. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 9 },
                new Product { Id = 70, Name = "Fashion Co. Kadın Kol Saati", Price = 1299.90, Image = "k70.webp", Explanation = "Kadın Kol Saati. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 9 },
                new Product { Id = 71, Name = "Luna Aksesuar Yeşil Kristal Görünümlü Küpe", Price = 1399.90, Image = "k71.webp", Explanation = "Yeşil Kristal Görünümlü Küpe. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 9 },
                new Product { Id = 72, Name = "Fashion Shades Klasik Çerçeveli Güneş Gözlüğü", Price = 1499.90, Image = "k72.webp", Explanation = "Klasik Çerçeveli Güneş Gözlüğü. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 9 },
                new Product { Id = 73, Name = "Sportiva Amerikan Futbolu Topu", Price = 599.90, Image = "k73.webp", Explanation = "Amerikan Futbolu Topu. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 10 },
                new Product { Id = 74, Name = "Sportiva Beyzbol Topu", Price = 349.90, Image = "k74.webp", Explanation = "Beyzbol Topu. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 10 },
                new Product { Id = 75, Name = "Sportiva Basketbol Topu", Price = 449.90, Image = "k75.webp", Explanation = "Basketbol Topu. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 10 },
                new Product { Id = 76, Name = "IsActivePlay Badminton Tüylü Top", Price = 549.90, Image = "k76.webp", Explanation = "Badminton Tüylü Top. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 10 },
                new Product { Id = 77, Name = "IsActivePlay Futbol Topu", Price = 299.90, Image = "k77.webp", Explanation = "Futbol Topu. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 10 },
                new Product { Id = 78, Name = "IsActivePlay Tenis Topu", Price = 399.90, Image = "k78.webp", Explanation = "Tenis Topu. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 10 },
                new Product { Id = 79, Name = "IsActivePlay Tenis Raketi", Price = 499.90, Image = "k79.webp", Explanation = "Tenis Raketi. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 10 },
                new Product { Id = 80, Name = "Sportiva Voleybol Topu", Price = 599.90, Image = "k80.webp", Explanation = "Voleybol Topu. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 10 },
                new Product { Id = 81, Name = "Huawei MateBook X Pro Dizüstü Bilgisayar", Price = 42999.90, Image = "k81.webp", Explanation = "MateBook X Pro Dizüstü Bilgisayar. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 82, Name = "Lenovo Yoga 920 Dizüstü Bilgisayar", Price = 32999.90, Image = "k82.webp", Explanation = "Yoga 920 Dizüstü Bilgisayar. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 83, Name = "Amazon Echo Plus Akıllı Hoparlör", Price = 3999.90, Image = "k83.webp", Explanation = "Echo Plus Akıllı Hoparlör. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 84, Name = "Apple Yuvarlak Kablosuz Şarj Ünitesi", Price = 1799.90, Image = "k84.webp", Explanation = "Yuvarlak Kablosuz Şarj Ünitesi. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 85, Name = "Beats Flex Kablosuz Kulak İçi Kulaklık", Price = 2999.90, Image = "k85.webp", Explanation = "Flex Kablosuz Kulak İçi Kulaklık. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 86, Name = "Realme C35 Akıllı Telefon", Price = 7999.90, Image = "k86.webp", Explanation = "C35 Akıllı Telefon. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 87, Name = "MutfakPlus Tezgâh Üstü Blender", Price = 1499.90, Image = "k87.webp", Explanation = "Tezgâh Üstü Blender. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 88, Name = "MutfakPlus Elektrikli El Blenderı", Price = 899.90, Image = "k88.webp", Explanation = "Elektrikli El Blenderı. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 89, Name = "MutfakPlus Kapaklı Metal Tencere", Price = 1299.90, Image = "k89.webp", Explanation = "Kapaklı Metal Tencere. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 4 },
                new Product { Id = 90, Name = "Calvin Klein CK One Parfüm", Price = 2499.90, Image = "k90.webp", Explanation = "CK One Parfüm. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 6 },
                new Product { Id = 91, Name = "Dell XPS 13 9300 Dizüstü Bilgisayar", Price = 49999.90, Image = "k91.webp", Explanation = "XPS 13 9300 Dizüstü Bilgisayar. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 92, Name = "Apple MagSafe Battery Pack Taşınabilir Şarj Ünitesi", Price = 2999.90, Image = "k92.webp", Explanation = "MagSafe Battery Pack Taşınabilir Şarj Ünitesi. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 93, Name = "Apple iPhone 12 MagSafe Erik Rengi Silikon Kılıf", Price = 1199.90, Image = "k93.webp", Explanation = "iPhone 12 MagSafe Erik Rengi Silikon Kılıf. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 94, Name = "Apple iPad Mini 2021 Yıldız Işığı Tablet", Price = 18999.90, Image = "k94.webp", Explanation = "iPad Mini 2021 Yıldız Işığı Tablet. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 8 },
                new Product { Id = 95, Name = "Gucci Bloom Parfüm", Price = 4499.90, Image = "k95.webp", Explanation = "Bloom Parfüm. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 6 },
                new Product { Id = 96, Name = "Evora Home Dekoratif Yapay Bitki", Price = 399.90, Image = "k96.webp", Explanation = "Dekoratif Yapay Bitki. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 4 },
                new Product { Id = 97, Name = "MutfakPlus Mutfak Kesme Tahtası", Price = 299.90, Image = "k97.webp", Explanation = "Mutfak Kesme Tahtası. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 4 },
                new Product { Id = 98, Name = "TatlıMola Paket Dondurma", Price = 149.90, Image = "k98.webp", Explanation = "Paket Dondurma. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 5 },
                new Product { Id = 99, Name = "FitLife Protein Tozu", Price = 1199.90, Image = "k99.webp", Explanation = "Protein Tozu. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 10 },
                new Product { Id = 100, Name = "MutfakPlus Çok Katlı Metal Beslenme Kabı", Price = 599.90, Image = "k100.webp", Explanation = "Çok Katlı Metal Beslenme Kabı. Katalog geliştirme için örnek ürün kaydı.", IsActive = true, CategoryId = 4 },
            });

    }
}