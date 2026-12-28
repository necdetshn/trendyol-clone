# ASP.NET Core E-Ticaret Demosu

Bu proje, ASP.NET Core MVC ile e-ticaret akışlarını öğrenmek için geliştirilmiş bağımsız bir demo mağazadır. Örnek katalogda 12 kategori ve 100 ürün kaydı bulunur. Vitrin yalnızca aktif ürünleri gösterir.

## Özellikler

- Kategoriye göre ürün listeleme, arama ve ürün detayları
- ASP.NET Core Identity ile kayıt, giriş ve e-postayla parola sıfırlama
- Kullanıcıya bağlı sepet ve ürün miktarı yönetimi
- Admin rolüyle erişilen ürün, kategori, kullanıcı ve rol yönetimi

## Yerel kurulum

.NET 10 SDK ve Entity Framework Core 10 komut satırı aracı gerekir. `dotnet ef` kurulu değilse aşağıdaki komutu bir kez çalıştırın.

```sh
dotnet tool install --global dotnet-ef --version 10.0.16
```

Proje klasöründe bağımlılıkları yükleyin, SQLite veritabanını oluşturun ve uygulamayı başlatın.

```sh
dotnet restore
dotnet ef database update
dotnet run --launch-profile http
```

Tarayıcıda [yerel mağazayı](http://localhost:5137) açın. İlk kurulumda örnek ürünler ve kategoriler oluşturulur. Kullanıcılar ve yönetici hesapları yerel veritabanında tutulur. Repoda hazır yönetici parolası bulunmaz.

## İsteğe bağlı e-posta ayarları

Parola sıfırlama e-postalarını göndermek için SMTP sağlayıcınızın sunucu, port ve TLS ayarlarını kontrol edin. Visual Studio'da projeye sağ tıklayıp **Manage User Secrets** menüsünden aşağıdaki alanları kendi bilgilerinizle doldurun.

```json
{
  "EmailSettings": {
    "UserName": "",
    "Password": "",
    "SenderEmail": "",
    "SenderName": "Demo"
  }
}
```

Development ortamında uygulama bu değerleri kullanıcı profilinden okur. Yerel veritabanı, yüklenen ürün fotoğrafları ve geliştirme ayarları Git dışında tutulur.

## Demo içeriği

Katalogdaki ürün isimleri ve fiyatlar örnektir. Orijinal arayüz görselleri ve ürün fotoğrafları yerel olarak tutulur. Klonlanan projede görsellerin görünmesi için kullanım izniniz olan dosyaları ilgili adlarla `wwwroot/image/` dizinine yerleştirin. Proje herhangi bir pazar yerinin resmî uygulaması değildir. Üçüncü taraf kütüphanelerin lisans dosyaları `wwwroot/lib` altında bulunur.
