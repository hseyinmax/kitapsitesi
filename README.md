# Kitapçı

ASP.NET Core MVC ve SQLite ile küçük bir kitapçı uygulaması. Üye olmadan kitap arayabilir ve sepetini hazırlayabilirsin. Sipariş vermek için giriş yapman gerekiyor. Ödeme adımı örnek amaçlı, gerçek ödeme alınmıyor.

![Kitapçı ana sayfası](docs/ana-sayfa.jpg)

[Sepet](docs/sepet.jpg) | [Sipariş](docs/siparis.jpg) | [Yönetim paneli](docs/yonetim.jpg)

## Çalıştırma

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) kurulu olmalı. Komutları `Kitapci.slnx` dosyasının bulunduğu klasörde çalıştır.

```powershell
dotnet run --project Web.UI
```

Site [localhost:5010](http://localhost:5010) adresinde açılır. Uygulama ilk açılışta SQLite veritabanını oluşturur ve örnek kitapları ekler.

## Yönetici hesabı

Paneli denemek istersen uygulamayı durdurup aşağıdaki örnekleri kendi bilgilerinle değiştir. En az 8 karakterlik bir şifre ve yeni bir e-posta adresi kullan. Mevcut bir üyeye bu yolla yönetici yetkisi verilmiyor.

```powershell
dotnet user-secrets set "Admin:Email" "admin@example.com" --project Web.UI
dotnet user-secrets set "Admin:Password" "KENDI-SIFREN" --project Web.UI
dotnet run --project Web.UI
```

Bu hesapla giriş yapınca kitapları, yazarları, kategorileri ve yayınevlerini düzenleyebilir, tüm siparişleri görebilirsin.

## Testler

Aynı klasörde `dotnet test` komutunu çalıştır. Testler için ayrı bir veritabanı kullanılır.
