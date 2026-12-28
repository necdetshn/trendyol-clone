using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace dotnet_trendyol.Migrations
{
    /// <inheritdoc />
    public partial class Update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Gender = table.Column<string>(type: "TEXT", nullable: true),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categorys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Url = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorys", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<int>(type: "INTEGER", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    RoleId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<double>(type: "REAL", nullable: false),
                    Image = table.Column<string>(type: "TEXT", nullable: true),
                    Explanation = table.Column<string>(type: "TEXT", nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Product_Categorys_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categorys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categorys",
                columns: new[] { "Id", "Name", "Url" },
                values: new object[,]
                {
                    { 1, "Kadın", "kadin" },
                    { 2, "Erkek", "erkek" },
                    { 3, "Anne & Çocuk", "anne-cocuk" },
                    { 4, "Ev & Yaşam", "ev-yasam" },
                    { 5, "Süpermarket", "supermarket" },
                    { 6, "Kozmetik", "kozmetik" },
                    { 7, "Ayakkabı & Çanta", "ayakkabi-canta" },
                    { 8, "Elektronik", "elektronik" },
                    { 9, "Saat & Aksesuar", "saat-aksesuar" },
                    { 10, "Spor & Outdoor", "spor-outdoor" },
                    { 11, "Flaş Ürünler", "flas-urunler" },
                    { 12, "Çok Satanlar", "cok-satanlar" }
                });

            migrationBuilder.InsertData(
                table: "Product",
                columns: new[] { "Id", "CategoryId", "Explanation", "Image", "IsActive", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, "Kadın Mavi Beyaz Desenli Kısa Elbise. Katalog geliştirme için örnek ürün kaydı.", "k1.webp", false, "ModaVista Kadın Mavi Beyaz Desenli Kısa Elbise", 699.89999999999998 },
                    { 2, 1, "Kadın Düğmeli Uzun Elbise. Katalog geliştirme için örnek ürün kaydı.", "k2.webp", false, "ModaVista Kadın Düğmeli Uzun Elbise", 799.89999999999998 },
                    { 3, 1, "Kadın Yeşil Straplez Kısa Elbise. Katalog geliştirme için örnek ürün kaydı.", "k3.webp", false, "Luna Style Kadın Yeşil Straplez Kısa Elbise", 899.89999999999998 },
                    { 4, 1, "Kadın Siyah Beyaz Ekose Elbise. Katalog geliştirme için örnek ürün kaydı.", "k4.webp", false, "Luna Style Kadın Siyah Beyaz Ekose Elbise", 649.89999999999998 },
                    { 5, 1, "Kadın Çiçek Desenli Uzun Elbise. Katalog geliştirme için örnek ürün kaydı.", "k5.webp", false, "Bella Moda Kadın Çiçek Desenli Uzun Elbise", 749.89999999999998 },
                    { 6, 1, "Kadın Kırmızı Askılı Uzun Elbise. Katalog geliştirme için örnek ürün kaydı.", "k6.webp", false, "Bella Moda Kadın Kırmızı Askılı Uzun Elbise", 849.89999999999998 },
                    { 7, 1, "Kadın Puantiyeli Askılı Elbise. Katalog geliştirme için örnek ürün kaydı.", "k7.webp", false, "Nova Wear Kadın Puantiyeli Askılı Elbise", 599.89999999999998 },
                    { 8, 1, "Kadın Bordo Uzun Kollu Elbise. Katalog geliştirme için örnek ürün kaydı.", "k8.webp", false, "Nova Wear Kadın Bordo Uzun Kollu Elbise", 699.89999999999998 },
                    { 9, 2, "Erkek Mavi Kareli Uzun Kollu Gömlek. Katalog geliştirme için örnek ürün kaydı.", "k9.webp", false, "Fashion Trends Erkek Mavi Kareli Uzun Kollu Gömlek", 649.89999999999998 },
                    { 10, 2, "Aorus Erkek Logolu Tişört. Katalog geliştirme için örnek ürün kaydı.", "k10.webp", false, "Gigabyte Aorus Erkek Logolu Tişört", 749.89999999999998 },
                    { 11, 2, "Erkek Ekose Desenli Gömlek. Katalog geliştirme için örnek ürün kaydı.", "k11.webp", true, "Classic Wear Erkek Ekose Desenli Gömlek", 499.89999999999998 },
                    { 12, 2, "Erkek Çiçek Desenli Kısa Kollu Gömlek. Katalog geliştirme için örnek ürün kaydı.", "k12.webp", true, "Casual Comfort Erkek Çiçek Desenli Kısa Kollu Gömlek", 599.89999999999998 },
                    { 13, 2, "Erkek Kareli Günlük Gömlek. Katalog geliştirme için örnek ürün kaydı.", "k13.webp", true, "Urban Chic Erkek Kareli Günlük Gömlek", 699.89999999999998 },
                    { 14, 7, "Air Jordan 1 Kırmızı Siyah Erkek Spor Ayakkabı. Katalog geliştirme için örnek ürün kaydı.", "k14.webp", true, "Nike Air Jordan 1 Kırmızı Siyah Erkek Spor Ayakkabı", 3999.9000000000001 },
                    { 15, 7, "Erkek Beyzbol Ayakkabısı. Katalog geliştirme için örnek ürün kaydı.", "k15.webp", true, "Nike Erkek Beyzbol Ayakkabısı", 3299.9000000000001 },
                    { 16, 7, "Future Rider Erkek Spor Ayakkabı. Katalog geliştirme için örnek ürün kaydı.", "k16.webp", true, "Puma Future Rider Erkek Spor Ayakkabı", 2799.9000000000001 },
                    { 17, 3, "Kolay Kavranan Çıngıraklı Bebek Topu. Katalog geliştirme için örnek ürün kaydı.", "k17.jpg", true, "Oball Kolay Kavranan Çıngıraklı Bebek Topu", 549.89999999999998 },
                    { 18, 3, "Winkel Kelebek Çıngırak ve Diş Kaşıyıcı. Katalog geliştirme için örnek ürün kaydı.", "k18.jpg", true, "Manhattan Toy Winkel Kelebek Çıngırak ve Diş Kaşıyıcı", 299.89999999999998 },
                    { 19, 3, "Renkli Bebek Aktivite Oyuncakları Seti. Katalog geliştirme için örnek ürün kaydı.", "k19.jpg", true, "Winfun Renkli Bebek Aktivite Oyuncakları Seti", 399.89999999999998 },
                    { 20, 3, "Elma Tasarımlı Bebek Kavrama Oyuncağı. Katalog geliştirme için örnek ürün kaydı.", "k20.jpg", true, "Hape Elma Tasarımlı Bebek Kavrama Oyuncağı", 499.89999999999998 },
                    { 21, 3, "Bulut Tasarımlı Duyusal Bebek Oyuncağı. Katalog geliştirme için örnek ürün kaydı.", "k21.jpg", true, "Skip Hop Bulut Tasarımlı Duyusal Bebek Oyuncağı", 249.90000000000001 },
                    { 22, 3, "Renkli Tırtıl Çıngırak ve Diş Kaşıyıcı. Katalog geliştirme için örnek ürün kaydı.", "k22.jpg", true, "MiniOyun Renkli Tırtıl Çıngırak ve Diş Kaşıyıcı", 349.89999999999998 },
                    { 23, 3, "Kız Çocuk Yazlık Elbise. Katalog geliştirme için örnek ürün kaydı.", "k23.webp", true, "MiniModa Kız Çocuk Yazlık Elbise", 449.89999999999998 },
                    { 24, 3, "Koala Pelüş Çıngıraklı Bebek Oyuncağı. Katalog geliştirme için örnek ürün kaydı.", "k24.png", true, "MiniOyun Koala Pelüş Çıngıraklı Bebek Oyuncağı", 549.89999999999998 },
                    { 25, 4, "Çift Kişilik Yatak ve Karyola. Katalog geliştirme için örnek ürün kaydı.", "k25.webp", true, "Annibale Colombo Çift Kişilik Yatak ve Karyola", 24999.900000000001 },
                    { 26, 4, "Salon Koltuğu. Katalog geliştirme için örnek ürün kaydı.", "k26.webp", true, "Annibale Colombo Salon Koltuğu", 32999.900000000001 },
                    { 27, 4, "Ahşap Görünümlü Başucu Komodini. Katalog geliştirme için örnek ürün kaydı.", "k27.webp", true, "Furniture Co. Ahşap Görünümlü Başucu Komodini", 1999.9000000000001 },
                    { 28, 4, "Saarinen Çalışma ve Toplantı Sandalyesi. Katalog geliştirme için örnek ürün kaydı.", "k28.webp", true, "Knoll Saarinen Çalışma ve Toplantı Sandalyesi", 5499.8999999999996 },
                    { 29, 4, "Aynalı Ahşap Banyo Dolabı ve Lavabo. Katalog geliştirme için örnek ürün kaydı.", "k29.webp", true, "Bath Trends Aynalı Ahşap Banyo Dolabı ve Lavabo", 12999.9 },
                    { 30, 4, "Aile Ağacı Dekoratif Fotoğraf Çerçevesi. Katalog geliştirme için örnek ürün kaydı.", "k30.webp", true, "Evora Home Aile Ağacı Dekoratif Fotoğraf Çerçevesi", 899.89999999999998 },
                    { 31, 4, "Dekoratif Bitki Saksısı. Katalog geliştirme için örnek ürün kaydı.", "k31.webp", true, "Evora Home Dekoratif Bitki Saksısı", 999.89999999999998 },
                    { 32, 4, "Dekoratif Masa Lambası. Katalog geliştirme için örnek ürün kaydı.", "k32.webp", true, "Evora Home Dekoratif Masa Lambası", 749.89999999999998 },
                    { 33, 5, "Taze Kırmızı Elma. Katalog geliştirme için örnek ürün kaydı.", "k33.webp", true, "TazeSepet Taze Kırmızı Elma", 69.900000000000006 },
                    { 34, 5, "Dana Biftek. Katalog geliştirme için örnek ürün kaydı.", "k34.webp", true, "TazeSepet Dana Biftek", 699.89999999999998 },
                    { 35, 5, "Tavuk Eti. Katalog geliştirme için örnek ürün kaydı.", "k35.webp", true, "TazeSepet Tavuk Eti", 199.90000000000001 },
                    { 36, 5, "Yemeklik Sıvı Yağ. Katalog geliştirme için örnek ürün kaydı.", "k36.webp", true, "MutfakPlus Yemeklik Sıvı Yağ", 179.90000000000001 },
                    { 37, 5, "Yumurta Paketi. Katalog geliştirme için örnek ürün kaydı.", "k37.webp", true, "TazeSepet Yumurta Paketi", 119.90000000000001 },
                    { 38, 5, "Cam Kavanoz Bal. Katalog geliştirme için örnek ürün kaydı.", "k38.webp", true, "Doğa Sofrası Cam Kavanoz Bal", 299.89999999999998 },
                    { 39, 5, "İçme Sütü. Katalog geliştirme için örnek ürün kaydı.", "k39.webp", true, "Doğa Sofrası İçme Sütü", 49.899999999999999 },
                    { 40, 5, "Çözünebilir Kahve. Katalog geliştirme için örnek ürün kaydı.", "k40.webp", true, "Nescafé Çözünebilir Kahve", 229.90000000000001 },
                    { 41, 6, "Lash Princess Siyah Maskara. Katalog geliştirme için örnek ürün kaydı.", "k41.webp", true, "Essence Lash Princess Siyah Maskara", 379.89999999999998 },
                    { 42, 6, "Aynalı Çok Renkli Göz Farı Paleti. Katalog geliştirme için örnek ürün kaydı.", "k42.webp", true, "Glamour Beauty Aynalı Çok Renkli Göz Farı Paleti", 129.90000000000001 },
                    { 43, 6, "Yüz Makyajı Pudrası. Katalog geliştirme için örnek ürün kaydı.", "k43.webp", true, "Velvet Touch Yüz Makyajı Pudrası", 229.90000000000001 },
                    { 44, 6, "Kırmızı Ruj. Katalog geliştirme için örnek ürün kaydı.", "k44.webp", true, "Chic Cosmetics Kırmızı Ruj", 329.89999999999998 },
                    { 45, 6, "Kırmızı Oje. Katalog geliştirme için örnek ürün kaydı.", "k45.webp", true, "Nail Couture Kırmızı Oje", 429.89999999999998 },
                    { 46, 6, "Super Leaves Sıvı El Sabunu. Katalog geliştirme için örnek ürün kaydı.", "k46.webp", true, "Attitude Super Leaves Sıvı El Sabunu", 179.90000000000001 },
                    { 47, 6, "Ultra Moisture Shea Yağlı Duş Jeli. Katalog geliştirme için örnek ürün kaydı.", "k47.webp", true, "Olay Ultra Moisture Shea Yağlı Duş Jeli", 279.89999999999998 },
                    { 48, 6, "Men Yüz ve Vücut Losyonu. Katalog geliştirme için örnek ürün kaydı.", "k48.webp", true, "Vaseline Men Yüz ve Vücut Losyonu", 379.89999999999998 },
                    { 49, 7, "Kadın Mavi El Çantası. Katalog geliştirme için örnek ürün kaydı.", "k49.webp", true, "Fashionista Kadın Mavi El Çantası", 799.89999999999998 },
                    { 50, 7, "Kadın Deri Omuz Çantası. Katalog geliştirme için örnek ürün kaydı.", "k50.webp", true, "Heshe Kadın Deri Omuz Çantası", 899.89999999999998 },
                    { 51, 7, "Kadın El Çantası. Katalog geliştirme için örnek ürün kaydı.", "k51.webp", true, "Prada Kadın El Çantası", 999.89999999999998 },
                    { 52, 7, "Kadın Beyaz Suni Deri Sırt Çantası. Katalog geliştirme için örnek ürün kaydı.", "k52.webp", true, "Urban Chic Kadın Beyaz Suni Deri Sırt Çantası", 1099.9000000000001 },
                    { 53, 7, "Kadın Siyah El Çantası. Katalog geliştirme için örnek ürün kaydı.", "k53.webp", true, "Elegance Collection Kadın Siyah El Çantası", 849.89999999999998 },
                    { 54, 7, "Kadın Kahverengi Siyah Topuklu Ayakkabı. Katalog geliştirme için örnek ürün kaydı.", "k54.webp", true, "Comfort Trends Kadın Kahverengi Siyah Topuklu Ayakkabı", 949.89999999999998 },
                    { 55, 7, "Kadın Siyah Sandalet. Katalog geliştirme için örnek ürün kaydı.", "k55.webp", true, "Calvin Klein Kadın Siyah Sandalet", 1049.9000000000001 },
                    { 56, 7, "Kadın Kırmızı Ayakkabı. Katalog geliştirme için örnek ürün kaydı.", "k56.webp", true, "Fashion Express Kadın Kırmızı Ayakkabı", 799.89999999999998 },
                    { 57, 8, "MacBook Pro 14 İnç Uzay Grisi Dizüstü Bilgisayar. Katalog geliştirme için örnek ürün kaydı.", "k57.webp", true, "Apple MacBook Pro 14 İnç Uzay Grisi Dizüstü Bilgisayar", 74999.899999999994 },
                    { 58, 8, "Zenbook Pro Çift Ekranlı Dizüstü Bilgisayar. Katalog geliştirme için örnek ürün kaydı.", "k58.webp", true, "Asus Zenbook Pro Çift Ekranlı Dizüstü Bilgisayar", 64999.900000000001 },
                    { 59, 8, "AirPods Kablosuz Kulaklık. Katalog geliştirme için örnek ürün kaydı.", "k59.webp", true, "Apple AirPods Kablosuz Kulaklık", 5999.8999999999996 },
                    { 60, 8, "AirPods Max Gümüş Kulak Üstü Kulaklık. Katalog geliştirme için örnek ürün kaydı.", "k60.webp", true, "Apple AirPods Max Gümüş Kulak Üstü Kulaklık", 19999.900000000001 },
                    { 61, 8, "iPhone Şarj Adaptörü ve Kablosu. Katalog geliştirme için örnek ürün kaydı.", "k61.webp", true, "Apple iPhone Şarj Adaptörü ve Kablosu", 999.89999999999998 },
                    { 62, 8, "iPhone 13 Pro Akıllı Telefon. Katalog geliştirme için örnek ürün kaydı.", "k62.webp", true, "Apple iPhone 13 Pro Akıllı Telefon", 34999.900000000001 },
                    { 63, 8, "Galaxy S10 Akıllı Telefon. Katalog geliştirme için örnek ürün kaydı.", "k63.webp", true, "Samsung Galaxy S10 Akıllı Telefon", 8999.8999999999996 },
                    { 64, 8, "Galaxy Tab S8 Plus Gri Tablet. Katalog geliştirme için örnek ürün kaydı.", "k64.webp", true, "Samsung Galaxy Tab S8 Plus Gri Tablet", 24999.900000000001 },
                    { 65, 9, "Kahverengi Deri Kayışlı Erkek Kol Saati. Katalog geliştirme için örnek ürün kaydı.", "k65.webp", true, "Fashion Timepieces Kahverengi Deri Kayışlı Erkek Kol Saati", 1499.9000000000001 },
                    { 66, 9, "Master Collection Erkek Kol Saati. Katalog geliştirme için örnek ürün kaydı.", "k66.webp", true, "Longines Master Collection Erkek Kol Saati", 1599.9000000000001 },
                    { 67, 9, "Datejust Erkek Kol Saati. Katalog geliştirme için örnek ürün kaydı.", "k67.webp", true, "Rolex Datejust Erkek Kol Saati", 1349.9000000000001 },
                    { 68, 9, "Ingenieur Otomatik Çelik Kol Saati. Katalog geliştirme için örnek ürün kaydı.", "k68.webp", true, "IWC Ingenieur Otomatik Çelik Kol Saati", 1449.9000000000001 },
                    { 69, 9, "Altın Rengi Kadın Kol Saati. Katalog geliştirme için örnek ürün kaydı.", "k69.webp", true, "Fashion Gold Altın Rengi Kadın Kol Saati", 1549.9000000000001 },
                    { 70, 9, "Kadın Kol Saati. Katalog geliştirme için örnek ürün kaydı.", "k70.webp", true, "Fashion Co. Kadın Kol Saati", 1299.9000000000001 },
                    { 71, 9, "Yeşil Kristal Görünümlü Küpe. Katalog geliştirme için örnek ürün kaydı.", "k71.webp", true, "Luna Aksesuar Yeşil Kristal Görünümlü Küpe", 1399.9000000000001 },
                    { 72, 9, "Klasik Çerçeveli Güneş Gözlüğü. Katalog geliştirme için örnek ürün kaydı.", "k72.webp", true, "Fashion Shades Klasik Çerçeveli Güneş Gözlüğü", 1499.9000000000001 },
                    { 73, 10, "Amerikan Futbolu Topu. Katalog geliştirme için örnek ürün kaydı.", "k73.webp", true, "Sportiva Amerikan Futbolu Topu", 599.89999999999998 },
                    { 74, 10, "Beyzbol Topu. Katalog geliştirme için örnek ürün kaydı.", "k74.webp", true, "Sportiva Beyzbol Topu", 349.89999999999998 },
                    { 75, 10, "Basketbol Topu. Katalog geliştirme için örnek ürün kaydı.", "k75.webp", true, "Sportiva Basketbol Topu", 449.89999999999998 },
                    { 76, 10, "Badminton Tüylü Top. Katalog geliştirme için örnek ürün kaydı.", "k76.webp", true, "IsActivePlay Badminton Tüylü Top", 549.89999999999998 },
                    { 77, 10, "Futbol Topu. Katalog geliştirme için örnek ürün kaydı.", "k77.webp", true, "IsActivePlay Futbol Topu", 299.89999999999998 },
                    { 78, 10, "Tenis Topu. Katalog geliştirme için örnek ürün kaydı.", "k78.webp", true, "IsActivePlay Tenis Topu", 399.89999999999998 },
                    { 79, 10, "Tenis Raketi. Katalog geliştirme için örnek ürün kaydı.", "k79.webp", true, "IsActivePlay Tenis Raketi", 499.89999999999998 },
                    { 80, 10, "Voleybol Topu. Katalog geliştirme için örnek ürün kaydı.", "k80.webp", true, "Sportiva Voleybol Topu", 599.89999999999998 },
                    { 81, 8, "MateBook X Pro Dizüstü Bilgisayar. Katalog geliştirme için örnek ürün kaydı.", "k81.webp", true, "Huawei MateBook X Pro Dizüstü Bilgisayar", 42999.900000000001 },
                    { 82, 8, "Yoga 920 Dizüstü Bilgisayar. Katalog geliştirme için örnek ürün kaydı.", "k82.webp", true, "Lenovo Yoga 920 Dizüstü Bilgisayar", 32999.900000000001 },
                    { 83, 8, "Echo Plus Akıllı Hoparlör. Katalog geliştirme için örnek ürün kaydı.", "k83.webp", true, "Amazon Echo Plus Akıllı Hoparlör", 3999.9000000000001 },
                    { 84, 8, "Yuvarlak Kablosuz Şarj Ünitesi. Katalog geliştirme için örnek ürün kaydı.", "k84.webp", true, "Apple Yuvarlak Kablosuz Şarj Ünitesi", 1799.9000000000001 },
                    { 85, 8, "Flex Kablosuz Kulak İçi Kulaklık. Katalog geliştirme için örnek ürün kaydı.", "k85.webp", true, "Beats Flex Kablosuz Kulak İçi Kulaklık", 2999.9000000000001 },
                    { 86, 8, "C35 Akıllı Telefon. Katalog geliştirme için örnek ürün kaydı.", "k86.webp", true, "Realme C35 Akıllı Telefon", 7999.8999999999996 },
                    { 87, 8, "Tezgâh Üstü Blender. Katalog geliştirme için örnek ürün kaydı.", "k87.webp", true, "MutfakPlus Tezgâh Üstü Blender", 1499.9000000000001 },
                    { 88, 8, "Elektrikli El Blenderı. Katalog geliştirme için örnek ürün kaydı.", "k88.webp", true, "MutfakPlus Elektrikli El Blenderı", 899.89999999999998 },
                    { 89, 4, "Kapaklı Metal Tencere. Katalog geliştirme için örnek ürün kaydı.", "k89.webp", true, "MutfakPlus Kapaklı Metal Tencere", 1299.9000000000001 },
                    { 90, 6, "CK One Parfüm. Katalog geliştirme için örnek ürün kaydı.", "k90.webp", true, "Calvin Klein CK One Parfüm", 2499.9000000000001 },
                    { 91, 8, "XPS 13 9300 Dizüstü Bilgisayar. Katalog geliştirme için örnek ürün kaydı.", "k91.webp", true, "Dell XPS 13 9300 Dizüstü Bilgisayar", 49999.900000000001 },
                    { 92, 8, "MagSafe Battery Pack Taşınabilir Şarj Ünitesi. Katalog geliştirme için örnek ürün kaydı.", "k92.webp", true, "Apple MagSafe Battery Pack Taşınabilir Şarj Ünitesi", 2999.9000000000001 },
                    { 93, 8, "iPhone 12 MagSafe Erik Rengi Silikon Kılıf. Katalog geliştirme için örnek ürün kaydı.", "k93.webp", true, "Apple iPhone 12 MagSafe Erik Rengi Silikon Kılıf", 1199.9000000000001 },
                    { 94, 8, "iPad Mini 2021 Yıldız Işığı Tablet. Katalog geliştirme için örnek ürün kaydı.", "k94.webp", true, "Apple iPad Mini 2021 Yıldız Işığı Tablet", 18999.900000000001 },
                    { 95, 6, "Bloom Parfüm. Katalog geliştirme için örnek ürün kaydı.", "k95.webp", true, "Gucci Bloom Parfüm", 4499.8999999999996 },
                    { 96, 4, "Dekoratif Yapay Bitki. Katalog geliştirme için örnek ürün kaydı.", "k96.webp", true, "Evora Home Dekoratif Yapay Bitki", 399.89999999999998 },
                    { 97, 4, "Mutfak Kesme Tahtası. Katalog geliştirme için örnek ürün kaydı.", "k97.webp", true, "MutfakPlus Mutfak Kesme Tahtası", 299.89999999999998 },
                    { 98, 5, "Paket Dondurma. Katalog geliştirme için örnek ürün kaydı.", "k98.webp", true, "TatlıMola Paket Dondurma", 149.90000000000001 },
                    { 99, 10, "Protein Tozu. Katalog geliştirme için örnek ürün kaydı.", "k99.webp", true, "FitLife Protein Tozu", 1199.9000000000001 },
                    { 100, 4, "Çok Katlı Metal Beslenme Kabı. Katalog geliştirme için örnek ürün kaydı.", "k100.webp", true, "MutfakPlus Çok Katlı Metal Beslenme Kabı", 599.89999999999998 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Product_CategoryId",
                table: "Product",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Product");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Categorys");
        }
    }
}
